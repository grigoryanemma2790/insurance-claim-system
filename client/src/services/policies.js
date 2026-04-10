import api from "./api";

export const getPolicies = () =>
  api.get("/policies");

export const getActivePolicies = () =>
  api.get("/policies/active");

export const createPolicy = (data) =>
  api.post("/policies", data);