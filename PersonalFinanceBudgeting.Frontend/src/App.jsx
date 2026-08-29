import { useEffect, useState } from "react";
import AccountCard from "./components/AccountCard";
import "./App.css";

function App() {
  const [accounts, setAccounts] = useState([]);

  async function loadAccounts() {
    try {
      const response = await fetch("http://localhost:5144/api/Account");
      const data = await response.json();
      setAccounts(data);
    } catch (error) {
      console.error("Error:", error);
    }
  }

  useEffect(() => {
    loadAccounts();
  }, []);

  return (
    <div>
      <h1>Personal Finance Budgeting</h1>

      <h2>Accounts</h2>

      {accounts.map((account) => (
        <AccountCard
          key={account.accountID}
          account={account}
          onAccountUpdated={loadAccounts}
        />
      ))}
    </div>
  );
}

export default App;