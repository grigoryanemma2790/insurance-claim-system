import { useEffect, useState } from "react";
import { getPolicies } from "../services/policies";

const Policies = () => {
  const [policies, setPolicies] = useState([]);

  useEffect(() => {
    getPolicies().then(res => setPolicies(res.data));
  }, []);

  return (
    <div>
      <h2>Policies</h2>

      <ul>
        {policies.map(p => (
          <li key={p.id}>
            {p.policyNumber} - {p.insuredObject}
          </li>
        ))}
      </ul>
    </div>
  );
};

export default Policies;