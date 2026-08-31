import { useState } from "react";
import "./AccountCard.css";
import TransactionList from "./TransactionList";

function AccountCard({ account, accounts, onAccountUpdated }) {
  const [showDeposit, setShowDeposit] = useState(false);
  const [showWithdraw, setShowWithdraw] = useState(false);
  const [showTransfer, setShowTransfer] = useState(false);

  const [amount, setAmount] = useState("");
  const [destinationAccount, setDestinationAccount] = useState("");

  function getDeposit() {
    setShowDeposit(true);
    setShowWithdraw(false);
    setShowTransfer(false);
  }

  function getWithdraw() {
    setShowWithdraw(true);
    setShowDeposit(false);
    setShowTransfer(false);
  }

  function getTransfer() {
    setShowTransfer(true);
    setShowDeposit(false);
    setShowWithdraw(false);
  }

  function cancelDeposit() {
    setShowDeposit(false);
    setAmount("");
  }

  function cancelWithdraw() {
    setShowWithdraw(false);
    setAmount("");
  }

  function cancelTransfer() {
    setShowTransfer(false);
    setAmount("");
    setDestinationAccount("");
  }

  async function submitDeposit() {
    try {
      const response = await fetch(
        `http://localhost:5144/api/Account/${account.userID}/deposit`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify({
            amount: Number(amount),
          }),
        }
      );

      if (!response.ok) {
        const error = await response.text();
        console.error(error);
        return;
      }

      await response.json();

      await onAccountUpdated();

      setShowDeposit(false);
      setAmount("");
    } catch (error) {
      console.error("Error:", error);
    }
  }

  async function submitWithdraw() {
    try {
      const response = await fetch(
        `http://localhost:5144/api/Account/${account.userID}/withdraw`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify({
            amount: Number(amount),
          }),
        }
      );

      if (!response.ok) {
        const error = await response.text();
        console.error(error);
        return;
      }

      await response.json();

      await onAccountUpdated();

      setShowWithdraw(false);
      setAmount("");
    } catch (error) {
      console.error("Error:", error);
    }
  }

  async function submitTransfer() {
    try {
      const response = await fetch(
        `http://localhost:5144/api/Account/${account.userID}/transfer/${destinationAccount}`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify({
            amount: Number(amount),
          }),
        }
      );

      if (!response.ok) {
        const error = await response.text();
        console.error(error);
        return;
      }

      await response.json();

      await onAccountUpdated();

      setShowTransfer(false);
      setAmount("");
      setDestinationAccount("");
    } catch (error) {
      console.error("Error:", error);
    }
  }

  return (
    <div className="account-card">
      <div className="account-header">
        <div>
          <p className="account-label">ACCOUNT</p>
          <h3>{account.accountType}</h3>
        </div>

        <div className="account-icon">
          {account.accountType === "Checking" ? "C" : "S"}
        </div>
      </div>

      <div className="account-balance">
        <p>Available balance</p>
        <h2>£{Number(account.balance).toFixed(2)}</h2>
      </div>

      <div className="account-actions">
        <button className="deposit-button" onClick={getDeposit}>
          Deposit
        </button>

        <button className="withdraw-button" onClick={getWithdraw}>
          Withdraw
        </button>

        <button className="transfer-button" onClick={getTransfer}>
          Transfer
        </button>
      </div>

      {showDeposit && (
        <div className="transaction-form">
          <h3>Deposit Money</h3>

          <input
            type="number"
            min="0"
            placeholder="Enter amount"
            value={amount}
            onChange={(event) => setAmount(event.target.value)}
          />

          <div className="form-actions">
            <button onClick={submitDeposit}>Deposit</button>
            <button onClick={cancelDeposit}>Cancel</button>
          </div>
        </div>
      )}

      {showWithdraw && (
        <div className="transaction-form">
          <h3>Withdraw Money</h3>

          <input
            type="number"
            min="0"
            placeholder="Enter amount"
            value={amount}
            onChange={(event) => setAmount(event.target.value)}
          />

          <div className="form-actions">
            <button onClick={submitWithdraw}>Withdraw</button>
            <button onClick={cancelWithdraw}>Cancel</button>
          </div>
        </div>
      )}

      {showTransfer && (
        <div className="transaction-form">
          <h3>Transfer Money</h3>

          <select
            value={destinationAccount}
            onChange={(event) => setDestinationAccount(event.target.value)}
          >
            <option value="">Select account</option>

            {accounts
              .filter(
                (otherAccount) =>
                  otherAccount.accountID !== account.accountID
              )
              .map((otherAccount) => (
                <option
                  key={otherAccount.accountID}
                  value={otherAccount.userID}
                >
                  {otherAccount.accountType}
                </option>
              ))}
          </select>

          <input
            type="number"
            min="0"
            placeholder="Enter amount"
            value={amount}
            onChange={(event) => setAmount(event.target.value)}
          />

          <div className="form-actions">
            <button onClick={submitTransfer}>Transfer</button>
            <button onClick={cancelTransfer}>Cancel</button>
          </div>
        </div>
      )}

      <TransactionList accountID={account.accountID} />
    </div>
  );
}

export default AccountCard;