import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  MenuItem,
  Button,
  IconButton
} from "@mui/material";
import { useEffect, useState } from "react";
import { getPolicies } from "../../services/policies";
import { GridCloseIcon } from "@mui/x-data-grid";
import { DatePicker, LocalizationProvider } from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import dayjs from "dayjs";

const ClaimsFilterDialog = ({
  open,
  onClose,
  filters,
  setFilters,
  onApply,
}) => {
  const [policies, setPolicies] = useState([]);

  useEffect(() => {
    getPolicies().then(res => setPolicies(res.data));
  }, []);

  const handleChange = (field, value) => {
    setFilters(prev => ({
      ...prev,
      [field]: value
    }));
  };

  const handleClear = () => {
    setFilters({
      status: "",
      policyId: "",
      minAmount: "",
      maxAmount: "",
      fromDate: "",
      toDate: "",
      createdFrom: "",
      createdTo: ""
    });
  };

  return (
    <Dialog open={open} onClose={onClose} fullWidth maxWidth="sm">
      <DialogTitle
        sx={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}
      >
        Filters
        <IconButton onClick={onClose}>
          <GridCloseIcon />
        </IconButton>
      </DialogTitle>

      <DialogContent
        sx={{ display: "flex", flexDirection: "column", gap: 2, mt: 1 }}
      >
        <TextField
          select
          label="Status"
          value={filters.status}
          onChange={(e) => handleChange("status", e.target.value)}
        >
          <MenuItem value="">All</MenuItem>
          <MenuItem value="Created">Created</MenuItem>
          <MenuItem value="Approved">Approved</MenuItem>
          <MenuItem value="Rejected">Rejected</MenuItem>
        </TextField>

        <TextField
          select
          label="Policy"
          value={filters.policyId}
          onChange={(e) => handleChange("policyId", e.target.value)}
        >
          <MenuItem value="">All</MenuItem>
          {policies.map((p) => (
            <MenuItem key={p.id} value={p.id}>
              {p.policyNumber}
            </MenuItem>
          ))}
        </TextField>

        <TextField
          label="Min Amount"
          type="number"
          value={filters.minAmount}
          onChange={(e) => handleChange("minAmount", e.target.value)}
        />

        <TextField
          label="Max Amount"
          type="number"
          value={filters.maxAmount}
          onChange={(e) => handleChange("maxAmount", e.target.value)}
        />

        <LocalizationProvider dateAdapter={AdapterDayjs}>
          <DatePicker
            label="Incident From"
            value={filters.fromDate ? dayjs(filters.fromDate) : null}
            onChange={(value) =>
              handleChange(
                "fromDate",
                value ? value.format("YYYY-MM-DD") : ""
              )
            }
          />

          <DatePicker
            label="Incident To"
            value={filters.toDate ? dayjs(filters.toDate) : null}
            onChange={(value) =>
              handleChange(
                "toDate",
                value ? value.format("YYYY-MM-DD") : ""
              )
            }
          />

          <DatePicker
            label="Created From"
            value={filters.createdFrom ? dayjs(filters.createdFrom) : null}
            onChange={(value) =>
              handleChange(
                "createdFrom",
                value ? value.format("YYYY-MM-DD") : ""
              )
            }
          />

          <DatePicker
            label="Created To"
            value={filters.createdTo ? dayjs(filters.createdTo) : null}
            onChange={(value) =>
              handleChange(
                "createdTo",
                value ? value.format("YYYY-MM-DD") : ""
              )
            }
          />

        </LocalizationProvider>
      </DialogContent>

      <DialogActions>
        <Button onClick={handleClear}>
          Clear
        </Button>

        <Button variant="contained" onClick={onApply}>
          Apply
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default ClaimsFilterDialog;