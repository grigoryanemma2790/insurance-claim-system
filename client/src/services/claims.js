import api from "./api";

export const getClaims = (params) =>
  api.get("/claims", { params });

export const createClaim = (data) =>
  api.post("/claims", data);

export const updateClaimStatus = (id, data) =>
  api.patch(`/claims/${id}/status`, data);