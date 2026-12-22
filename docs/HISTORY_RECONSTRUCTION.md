# Reconstructing financial history from statements, receipts and a personal spreadsheet

This guide describes how to rebuild the past movements of a person's accounts (savings, wallets, credit cards, loans) from the documents they already have, and how to load them into Finance App. It was written after doing it once with an AI assistant, so that another user can repeat the process, or a similar one, with the assistant they trust.

It is a process guide, not a feature of the app: nothing here runs inside the API or the UI. The app only receives the result through its normal endpoints.

## 1. Principles

1. **Sources of truth, in order:** bank statements > payment receipts > the person's own spreadsheet > the person's memory. A lower source fills gaps in a higher one; it never overrides it.
2. **Notes are the truth inside the app.** An account's balance is the sum of its notes (ADR-0021), so the reconstruction is a list of notes. There are no opening balances: money or debt that existed before the first statement is one note called "Saldo inicial".
3. **Review before loading.** Everything is generated as files first (CSV + a review workbook). Nothing reaches the app until the person has reviewed it and said so.
4. **Never guess a link.** A transfer between two own accounts is linked only when both sides appear in the sources (same amount, close dates). Otherwise each side is a single note with a comment. Not every movement has a clear origin or destination, and that is acceptable.
5. **Every inferred value is flagged.** Anything not read directly from a statement (spreadsheet values, residual differences, inferred entries) carries a flag and a comment that says where it came from.
6. **The real instance is protected.** Development and trials use the test instance. The real one is backed up (a data export is enough) right before loading, and only when the person asks for the load.
7. **Privacy.** Statements contain IDs, names and account numbers. They stay on the person's machine; nothing is sent to external services, and the documentation (like this guide) is written without personal data.

## 2. Inputs

Ask the person for, and inventory:

| Input | What it gives | Typical problems |
|-------|---------------|------------------|
| Statements of savings accounts and wallets | Every movement with date, amount, counterpart text, and the closing balance per month | Some entries are missing from the list but included in the closing balance (for example card advances deposited into the account) |
| Credit card statements | Purchases, instalments, interest, fees, payments, and a summary (previous balance, charges, payments, new balance) | Late-posted purchases, deferred purchases repeated every month, bank adjustments that come in pairs, several cards (main and additional) in one statement |
| Loan statements | Capital after each cut, instalment paid, interest, insurance | Missing months; payment details not shown |
| Payment receipts (PSE, Aval Pay, ePayco, bank apps) | Real payee behind a gateway, origin account of the money, exact date and amount | Scanned images without text; duplicated receipts; receipts saved in the folder of a different month |
| The person's spreadsheet | Their own month-by-month tracking: expected statements per card, payments, advances, who paid what | Values are estimates (for example interest computed by the person), labels can be stale |
| Answers from the person | Context no document has: loans between family members, cash sales, which account was used for what | Must be written down, because they decide how notes are commented and linked |

Before starting, agree with the person on:
- which accounts are in scope and from which date (for example: savings and wallets for the whole current year; cards and loans from the first statement available);
- how detailed the result must be (every movement, or monthly totals);
- how to treat third parties (relatives who pay part of a debt, money that "crosses" between people): usually a comment in the note, not an account;
- accounts that are left out on purpose (closed cards, old investments, foreign-currency sides of a card that was paid in local currency).

## 3. Process

### 3.1 Extract text

- PDFs: `pdftotext -layout` keeps the columns. Password-protected statements usually take the holder's ID as password (`-upw`). Never write the password into a file that leaves the machine.
- Scans and images have no text: list them and either OCR them or leave them for the person to read. Do not drop them silently.
- Keep one text file per document, named after its folder and file, so every note can point back to its source.

### 3.2 Parse each institution into rows

Write one small parser per statement format (each bank, each product). Every parser outputs the same columns: `account, date, type (Debit/Credit), amount, description, instalments, rate, source`.

Validate each statement before using it:
- **Rows vs. summary:** the sum of the parsed charges and credits equals the statement's own summary. If not, the parser is wrong (a missed line format, a wrapped description, a number format).
- **Chain:** the closing balance of one statement equals the opening balance of the next. A break means a missing or duplicated statement (files get misnamed or saved twice).
- **Number formats:** the same folder can mix `1.234,56` and `1,234.56`. Normalize explicitly.

### 3.3 Remove duplicates across statements

Card statements repeat things: deferred purchases appear every month with the next instalment, purchases from the last day of a cut appear in the next one, and a few banks list the same movement in two sections. Rules that worked:
- a purchase is new when it is the first instalment (`1/N`) or has no instalments, and it was not in the previous statement (key: date, original amount, first amount);
- compare consecutive statements as multisets (date, value, kind), so two equal purchases on the same day are kept;
- pairs of bank adjustments that cancel each other (re-deferrals: a debit and a credit for the same capital) become one net note per date.

### 3.4 Build the notes per account type

| Situation | Note(s) in the app |
|-----------|--------------------|
| Balance before the first statement | One note "Saldo inicial" at the day before the first period (credit for money, debit for debt) |
| Card purchase in one instalment | Debit note on the card |
| Card purchase in instalments | Card purchase (`POST api/Purchase`) with instalments and monthly rate (ADR-0017) |
| Card interest of a cut | One debit note per cut with the interest the bank actually charged (ADR-0018); fees and insurance as separate debits |
| Card cash advance to a savings account | Purchase with `IsAdvance` on the card, plus a credit on the savings account. They cannot be one transfer (a transfer has no instalment plan), so they are linked by comments |
| Payment from an own account to a card or loan | Transfer (`POST api/Transfer`) when both sides are in the sources; otherwise a credit on the card/loan with "origin not identified" |
| Debt moved from one bank to another (portfolio sale, consolidation) | Transfer from the old card to the new one for the amount the new bank received; the old card ends at 0 |
| Purchase of another debt ("compra de cartera") | Debit on the card that buys it, linked to the payment of the debt it pays |
| Loan | Disbursement (debit), each payment (credit), and per cut one debit "interest, insurance and arrears" = paid − capital reduction. If that number is negative, a payment is missing: register it as "payment not identified (capital reduction)" instead of negative interest |
| Payment made by a third party (relative) | Credit on the loan/card with a comment naming the agreement; no account for the third party |

### 3.5 Link transfers

Match an outgoing movement of one own account with an incoming one of another by exact amount and a date window (a few days for wallets, up to a week for card payments). Use the counterpart text as a filter ("Pagaste tu tarjeta", the bank's name). Link only one-to-one matches; leave the rest as single notes with a comment.

### 3.6 Fill gaps

When the statement chain breaks (a missing month):
1. take from the spreadsheet everything it says about that period (purchases, advances, payments, interest);
2. add those as notes flagged "from the spreadsheet";
3. add one residual note with the difference between the chained balances and what the spreadsheet explains, flagged "missing statement".

The residual keeps the account matching the next real statement and shows the person how much is still unexplained.

### 3.7 Inferred entries

Some statements include in their closing balance entries they do not list. Compute the monthly gap (closing balance − sum of listed movements) and look for its explanation in other accounts: in practice the gap matched, to the peso, a subset of card advances of the same or the next month. Search subsets of up to three candidates with an exact sum; if one matches, register the entry with that explanation; if none does, register it flagged "inferred from the statement balance".

### 3.8 Cross-check with receipts

Parse every receipt into `date, amount, payee, origin bank`. Then match each one against the notes (same amount ±1, date ±12 days). Receipts are what reveal:
- the real payee behind a payment gateway (a gateway name in the statement can be a utility, a card payment or a tax office);
- the origin account of a payment that the destination statement shows without origin (for example a loan instalment paid from an account that is not being reconstructed);
- payments made from a wallet that never reached a statement;
- who actually paid (receipts saved under a relative's name).

Receipts with no matching note go to the list of doubts.

### 3.9 Categorize

Classify with ordered regular expressions over the statement text (first match wins), case-insensitive, with a category, a concept and a default comment. Start with recurring recipients (groceries, the pet food supplier, utilities, rent, payroll) and gateways resolved through receipts. Leave the rest as "uncategorized" for the person: guessing categories of transfers to individuals is worse than asking.

Concepts that do not exist in the person's app are proposed in the review workbook and created before loading; the person edits or deletes them later.

### 3.10 Check balances

For every cut of every account, compare the balance the statement reports with the sum of the reconstructed notes up to that date. Explain each difference in writing. In practice the remaining differences were:
- purchases made on the cut day that the bank billed in the next cut (they cancel out in the next check);
- one-peso roundings;
- payments the bank applied but did not list.

A difference that cannot be explained this way is a bug in the parsing or the linking.

### 3.11 Review workbook

Generate a workbook for the person with:
- **Summary:** per account, whether it exists in the app, type, institution, coverage, number of notes, reconstructed final balance;
- **Balance check:** every cut, expected vs. computed, difference and explanation;
- **Doubts:** open questions, with a column for the answer;
- **Concepts:** categories and concepts used, marked existing or new;
- **one sheet per account:** date, type, amount, statement text, category, concept, comment, instalments, rate, advance, linked account, flag, source, and a "load? (Y/N)" column. Flagged rows are highlighted.

Iterate: the person answers, the rules change, everything is regenerated from the sources (never hand-edit the generated files).

### 3.12 Load

Only after the person approves:
1. back up the real instance (a data export is enough);
2. sign in as the person (the token comes from them, not from the database);
3. create the missing accounts, card data (`PUT api/Account/{id}/card`), loan conditions (`PUT api/Account/{id}/loan`), categories and concepts;
4. load the notes in date order. Asset accounts reject a balance below zero, so within a day load credits before debits. Use `POST api/Transfer` for linked pairs, `POST api/Purchase` for instalment purchases and advances, `POST api/Note` for the rest;
5. compare the balances in the app with the balance checks of 3.10;
6. never write to the database directly: the API applies the business rules.

## 4. Keep the state in writing

The process is long and runs over several sessions (an assistant's context fills up and gets summarized). Keep a state file next to the scripts with: the person's requests and answers verbatim, the decisions taken, the accounts and their ids in the app, the files produced, the pending questions and the next step. Update it at every milestone. Without it, decisions are lost and get asked again.

## 5. Lessons

- Folders are not reliable: statements of one product saved in another's folder, one month saved twice under two names. The chain check finds them.
- A savings statement can omit entries that its closing balance includes.
- A card can be closed and its debt moved to another bank; model it as a transfer, not as a payment.
- Gateways (PSE processors, payment aggregators) hide the payee; receipts reveal it.
- The person's spreadsheet is the best source for missing months, but its interest figures are estimates: flag them.
- Third parties paying part of a debt are common; a comment on each note is enough and keeps balances correct.
- Ask the person instead of guessing: most open items were solved by one sentence from them.

## 6. Prompt to start with another assistant

> I want to rebuild the movements of my accounts from my statements and receipts, which are in `<folder>`, and load them into my Finance App instance at `<url>`. Follow `docs/HISTORY_RECONSTRUCTION.md`. The accounts are: `<list, with type and institution>`. The statement passwords are `<how to obtain them>`. My spreadsheet `<file>` tracks month by month what each card charged and what I paid. Statements and receipts are the source of truth. Before loading anything, give me a review workbook and your questions, and keep a state file updated so the work can continue in another session. Do not send my documents or personal data to any external service.
