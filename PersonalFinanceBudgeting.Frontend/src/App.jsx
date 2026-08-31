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
    <div className="app">
      <header className="header">
        <h1>Personal Finance</h1>
        <p>Manage your accounts and track your finances.</p>
      </header>

      <main>
        <section>
          <h2>My Accounts</h2>

          <div className="accounts">
            {accounts.map((account) => (
              <AccountCard
                key={account.accountID}
                account={account}
                accounts={accounts}
                onAccountUpdated={loadAccounts}
              />
            ))}
          </div>
        </section>
      </main>
    </div>
  );
}

export default App;