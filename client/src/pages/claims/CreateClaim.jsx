import { Box } from "@mui/material";
import { useNavigate } from "react-router-dom";
import { createClaim } from "../../services/claims";
import ClaimForm from "../../components/claims/ClaimForm";

const CreateClaim = () => {
  const navigate = useNavigate();

  const handleCreate = async (data) => {
    try {
      await createClaim(data);
      navigate("/claims");
    } catch (err) {
      console.error(err);
      alert("Failed to create claim");
    }
  };

  return (
    <Box p={3}>
      <ClaimForm onSubmit={handleCreate} />
    </Box>
  );
};

export default CreateClaim;