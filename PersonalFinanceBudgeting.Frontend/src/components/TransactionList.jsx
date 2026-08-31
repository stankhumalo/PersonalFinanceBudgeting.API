import { useEffect, useState } from "react";
import "./TransactionList.css";

function TransactionList({ accountID }) {
  const [transactions, setTransactions] = useState([]);
  const [showTransactions, setShowTransactions] = useState(false);

  useEffect(() => {
    fetch(`http://localhost:5144/api/Account/${accountID}/transactions`)
      .then((response) => response.json())
      .then((data) => setTransactions(data))
      .catch((error) => console.error("Error:", error));
  }, [accountID]);

  function getTransactionClass(description) {
    if (description === "Deposit" || description === "Transfer In") {
      return "transaction-amount positive";
    }

    return "transaction-amount negative";
  }

  function getTransactionPrefix(description) {
    if (description === "Deposit" || description === "Transfer In") {
      return "+";
    }

    return "-";
  }

  return (
    <div className="transaction-list">
      <button
        className="transaction-toggle"
        onClick={() => setShowTransactions(!showTransactions)}
      >
        <div className="transaction-heading">
          <span>Transaction History</span>

          <span className="transaction-hint">
            {showTransactions
              ? "Hide transactions"
              : "Click to view your recent activity"}
          </span>
        </div>

        <span className="transaction-arrow">
          {showTransactions ? "▲" : "▼"}
        </span>
      </button>

      {showTransactions && (
        <div className="transaction-container">
          {transactions.length === 0 ? (
            <p className="no-transactions">No transactions yet.</p>
          ) : (
            transactions.map((transaction) => (
              <div
                className="transaction"
                key={transaction.transactionID}
              >
                <div className="transaction-icon">
                  {transaction.description === "Deposit" && "+"}
                  {transaction.description === "Withdrawal" && "-"}
                  {transaction.description === "Transfer In" && "→"}
                  {transaction.description === "Transfer Out" && "←"}
                </div>

                <div className="transaction-details">
                  <p className="transaction-description">
                    {transaction.description}
                  </p>

                  <p className="transaction-payee">
                    {transaction.payee}
                  </p>
                </div>

                <div className="transaction-right">
                  <p className={getTransactionClass(transaction.description)}>
                    {getTransactionPrefix(transaction.description)}
                    £{transaction.amount}
                  </p>

                  <p className="transaction-date">
                    {new Date(transaction.date).toLocaleDateString()}
                  </p>
                </div>
              </div>
            ))
          )}
        </div>
      )}
    </div>
  );
}

export default TransactionList;