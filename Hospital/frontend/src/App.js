import { useState } from 'react';

function App() {
  const [products, setProducts] = useState([]);
  const [stats, setStats] = useState([]);
  const [specsCount, setSpecsCount] = useState([]);
  const [deptSpecs, setDeptSpecs] = useState([]);
  
  const [name, setName] = useState("");
  const [premium, setPremium] = useState(0);
  const [salary, setSalary] = useState(0);
  const [depID, setdepID] = useState(0);
  const [inputValue, setInputValue] = useState(0);

  const fetchDetailed = () => {
    fetch("https://localhost:7174/Products/details")
      .then(res => res.json())
      .then(data => setProducts(data));
  };

  const fetchSalaryAbove = () => {
    fetch(`https://localhost:7174/Products/salary-above/${inputValue}`)
      .then(res => res.json())
      .then(data => setProducts(data));
  };

  const fetchByDepartment = () => {
    fetch(`https://localhost:7174/Products/by-department/${inputValue}`)
      .then(res => res.json())
      .then(data => setProducts(data));
  };

  const fetchBySpecialization = () => {
    fetch(`https://localhost:7174/Products/by-specialization/${inputValue}`)
      .then(res => res.json())
      .then(data => setProducts(data));
  };

  const fetchSpecsCount = () => {
    fetch("https://localhost:7174/api/specializations/with-doctor-count")
      .then(res => res.json())
      .then(data => setSpecsCount(data));
  };

  const fetchStats = () => {
    fetch("https://localhost:7174/api/departments/statistics")
      .then(res => res.json())
      .then(data => setStats(data));
  };

  const fetchDeptSpecs = () => {
    fetch("https://localhost:7174/api/departments/with-specializations")
      .then(res => res.json())
      .then(data => setDeptSpecs(data));
  };

  const handleAddProduct = (e) => {
    e.preventDefault();
    const newProduct = { name, premium, salary, departmentID: depID };
    fetch("https://localhost:7174/Products", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(newProduct)
    }).then(() => fetchDetailed());
  };

  return (
    <div style={{ padding: "20px" }}>
      <form onSubmit={handleAddProduct}>
        <input type="text" placeholder="Ім'я" onChange={e => setName(e.target.value)} />
        <input type="number" placeholder="Зарплата" onChange={e => setSalary(Number(e.target.value))} />
        <input type="number" placeholder="Премія" onChange={e => setPremium(Number(e.target.value))} />
        <input type="number" placeholder="ID Департаменту" onChange={e => setdepID(Number(e.target.value))} />
        <button type="submit">Додати</button>
      </form>

      <div style={{ margin: "20px 0" }}>
        <input type="number" placeholder="ID або значення" onChange={e => setInputValue(e.target.value)} />
        <button onClick={fetchDetailed}>Всі деталі</button>
        <button onClick={fetchSalaryAbove}>ЗП вище</button>
        <button onClick={fetchByDepartment}>Відділення</button>
        <button onClick={fetchBySpecialization}>Спеціалізація</button>
        <button onClick={fetchSpecsCount}>К-сть у спец.</button>
        <button onClick={fetchStats}>Статистика</button>
        <button onClick={fetchDeptSpecs}>Спец. у відд.</button>
      </div>

      <h2>Список лікарів</h2>
      <table border="1" cellPadding="10" style={{ borderCollapse: "collapse", width: "100%" }}>
        <thead>
          <tr>
            <th>ID</th>
            <th>Ім'я</th>
            <th>Зарплата + Премія</th>
            <th>Відділення</th>
            <th>Спеціалізації</th>
          </tr>
        </thead>
        <tbody>
          {products.map(p => (
            <tr key={p.id}>
              <td>{p.id}</td>
              <td>{p.name}</td>
              <td>{p.salary} + {p.premium}</td>
              <td>{p.departmentName ? p.departmentName : "-"}</td>
              <td>{p.specializations?.map(s => s.name).join(", ") ? p.specializations?.map(s => s.name).join(", ") : "-"}</td>
            </tr>
          ))}
        </tbody>
      </table>

      {stats.length > 0 && (
        <div>
          <h2>Фінансова статистика</h2>
          <table border="1" cellPadding="10" style={{ borderCollapse: "collapse", width: "100%" }}>
            <thead>
              <tr>
                <th>Відділення</th>
                <th>Витрати</th>
                <th>Середня ЗП</th>
                <th>Кількість</th>
              </tr>
            </thead>
            <tbody>
              {stats.map(s => (
                <tr key={s.id}>
                  <td>{s.name}</td>
                  <td>{s.totalExpenses}</td>
                  <td>{s.averageSalary.toFixed(2)}</td>
                  <td>{s.doctorCount}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {specsCount.length > 0 && (
        <div>
          <h2>Спеціалізації</h2>
          {specsCount.map(s => <p key={s.id}>{s.name}: {s.doctorCount} лікарів</p>)}
        </div>
      )}

      {deptSpecs.length > 0 && (
        <div>
          <h2>Напрямки відділень</h2>
          {deptSpecs.map(d => <p key={d.id}><b>{d.name}:</b> {d.specializations.join(", ")}</p>)}
        </div>
      )}
    </div>
  );
}

export default App;