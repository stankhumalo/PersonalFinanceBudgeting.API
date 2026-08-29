import { useState } from "react";

function AccountCard({ account, onAccountUpdated }) {
  const [showDeposit, setShowDeposit] = useState(false);
  const [amount, setAmount] = useState("");
  const [showWithdraw, setShowWithdraw] = useState(false);

  function getDeposit() {
    setShowDeposit(true);
  }

  function getWithdraw() {
    setShowWithdraw(true);
  }

  function cancelDeposit() {
    setShowDeposit(false);
    setAmount("");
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
        },
      );

      if (!response.ok) {
        const error = await response.text();
        console.error(error);
        return;
      }

      const updatedAccount = await response.json();

      console.log("Deposit successful:", updatedAccount);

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
        },
      );

      if (!response.ok) {
        const error = await response.text();
        console.error(error);
        return;
      }

      const updatedAccount = await response.json();

      console.log("Withdrawal successful:", updatedAccount);

      await onAccountUpdated();
      setShowWithdraw(false);
      setAmount("");
    } catch (error) {
      console.error("Error:", error);
    }
  }

  return (
    <div>
      <p>Account: {account.accountType}</p>
      <p>Balance: £{account.balance}</p>

      <button onClick={getDeposit}>Deposit</button>
      <button onClick={getWithdraw}>Withdraw</button>
      {showWithdraw && (
        <div>
          <h3>Withdraw Money</h3>

          <input
            type="number"
            placeholder="Enter amount"
            value={amount}
            onChange={(event) => setAmount(event.target.value)}
          />

          <button onClick={submitWithdraw}>Withdraw</button>
        </div>
      )}

      {showDeposit && (
        <div>
          <h3>Deposit Money</h3>

          <input
            type="number"
            placeholder="Enter amount"
            value={amount}
            onChange={(event) => setAmount(event.target.value)}
          />

          <button onClick={submitDeposit}>Deposit</button>
          <button onClick={cancelDeposit}>Cancel</button>
        </div>
      )}
    </div>
  );
}

export default AccountCard;
