import { useEffect, useState } from "react";
import {
  Box,
  Button,
  TextField,
  MenuItem,
  Typography,
  Stack,
  FormControl,
  InputLabel,
  Select,
} from "@mui/material";
import { getPolicies } from "../../services/policies";
import { DatePicker, LocalizationProvider } from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import dayjs from "dayjs";

const ClaimForm = ({
  initialValues = {},
  onSubmit,
  loading = false,
  isEdit = false
}) => {
  const [form, setForm] = useState({
    policyId: "",
    incidentDate: "",
    amount: "",
    description: "",
    ...initialValues
  });

  const [policies, setPolicies] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    getPolicies().then((res) => setPolicies(res.data));
  }, []);

  const handleChange = (field, value) => {
    setForm((prev) => ({ ...prev, [field]: value }));
  };

  const handleSubmit = () => {
    setError("");

    if (!form.policyId || !form.incidentDate || !form.amount) {
      setError("Please fill required fields");
      return;
    }

    if (Number(form.amount) <= 0) {
      setError("Amount must be greater than 0");
      return;
    }

    if (dayjs(form.incidentDate).isAfter(dayjs())) {
      setError("Incident date cannot be in the future");
      return;
    }

    onSubmit({
      ...form,
      amount: Number(form.amount)
    });
  };

  return (
    <Box
      sx={{
        maxWidth: 500,
        mx: "auto",
        p: 4,
        backgroundColor: "#fff",
        borderRadius: 3,
        boxShadow: "0px 4px 20px rgba(0,0,0,0.05)"
      }}
    >

      {error && (
        <Typography color="error" mb={2} textalign="center">
          {error}
        </Typography>
      )}

      <Stack spacing={2}>
        <FormControl
          fullWidth
          size="small"
          sx={{
            "& .MuiOutlinedInput-root": {
              height: 50
            }
          }}
        >
          <InputLabel id="policy-label">Policy</InputLabel>

          <Select
            labelId="policy-label"
            value={form.policyId}
            label="Policy"
            onChange={(e) => handleChange("policyId", e.target.value)}
          >
            <MenuItem value="">
              <em>Select Policy</em>
            </MenuItem>

            {policies.map((p) => (
              <MenuItem key={p.id} value={p.id}>
                {p.policyNumber}
              </MenuItem>
            ))}
          </Select>
        </FormControl>

        <Box display="flex" gap={2}>
          <LocalizationProvider dateAdapter={AdapterDayjs}>
            <DatePicker
              label="Incident Date"
              value={form.incidentDate ? dayjs(form.incidentDate) : null}
              onChange={(value) =>
                handleChange(
                  "incidentDate",
                  value ? value.format("YYYY-MM-DD") : ""
                )
              }
              slotProps={{
                textField: {
                  fullWidth: true,
                  sx: { mb: 2 }
                }
              }}
            />
          </LocalizationProvider>

          <TextField
            fullWidth
            type="number"
            label="Amount"
            value={form.amount}
            onChange={(e) => handleChange("amount", e.target.value)}
          />
        </Box>

        <TextField
          fullWidth
          multiline
          rows={3}
          label="Description"
          value={form.description}
          onChange={(e) => handleChange("description", e.target.value)}
        />

        <Button
          variant="contained"
          fullWidth
          onClick={handleSubmit}
          disabled={loading}
          sx={{ mt: 1 }}
        >
          {loading
            ? "Processing..."
            : isEdit
              ? "Update Claim"
              : "Create Claim"}
        </Button>
      </Stack>
    </Box>
  );
};

export default ClaimForm;