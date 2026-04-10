import { useEffect, useState, useContext } from "react";
import { Box, Button, Typography, Dialog, DialogTitle, DialogContent, IconButton, Chip } from "@mui/material";
import { DataGrid } from "@mui/x-data-grid";
import CloseIcon from "@mui/icons-material/Close";
import dayjs from "dayjs";
import { useNavigate } from "react-router-dom";
import { createClaim, getClaims, updateClaimStatus } from "../../services/claims";
import ClaimsTable from "../../components/claims/ClaimsTable";
import ClaimsFilterDialog from "../../components/claims/ClaimsFilterDialog";
import ClaimForm from "../../components/claims/ClaimForm";
import { AuthContext } from "../../context/AuthContext";
import { ClaimStatus } from "../../constants/claimStatus.jsx";

const Claims = () => {
  const [data, setData] = useState({ items: [], totalCount: 0 });
  const [loading, setLoading] = useState(false);

  const [openFilter, setOpenFilter] = useState(false);
  const [openCreate, setOpenCreate] = useState(false);

  const [filters, setFilters] = useState({
    status: "",
    policyId: "",
    minAmount: "",
    maxAmount: "",
    fromDate: "",
    toDate: "",
    createdFrom: "",
    createdTo: ""
  });

  const [draftFilters, setDraftFilters] = useState({
    status: "",
    policyId: "",
    minAmount: "",
    maxAmount: "",
    fromDate: "",
    toDate: "",
    createdFrom: "",
    createdTo: ""
  });


  const { user, logout } = useContext(AuthContext);

  const [pagination, setPagination] = useState({
    page: 1,
    pageSize: 5
  });

  const [sorting, setSorting] = useState({
    sortBy: "createdAt",
    sortDirection: "desc"
  });

  const isEmployee = user.role === "Employee";
  const cleanParams = (obj) =>
    Object.fromEntries(
      Object.entries(obj).filter(([_, v]) => v !== "" && v !== null)
    );

  const fetchClaims = async () => {
    setLoading(true);

    try {
      const res = await getClaims(
        cleanParams({
          ...filters,
          ...pagination,
          ...sorting
        })
      );

      setData(res.data);
    } catch (err) {
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchClaims();
  }, [pagination, sorting, filters]);

  const baseColumns = [
    {
      field: "description",
      headerName: "Description",
      sortable: false,
      filterable: false,
      flex: 2
    },

    {
      field: "status",
      headerName: "Status",
      filterable: false,
      flex: 1,
      renderCell: (params) => {
        const map = {
          Created: "warning",
          Approved: "success",
          Rejected: "error"
        };

        return (
          <Chip
            label={params.value}
            color={map[params.value]}
            size="small"
          />
        );
      }
    },

    {
      field: "amount",
      headerName: "Amount",
      flex: 1,
      filterable: false,
      valueFormatter: (value) =>
        value != null ? `$${value}` : ""
    },

    {
      field: "incidentDate",
      headerName: "Incident Date",
      flex: 1,
      filterable: false,
      valueFormatter: (value) =>
        value ? dayjs(value).format("DD MMM YYYY") : ""
    },

    {
      field: "createdAt",
      headerName: "Created At",
      flex: 1,
      filterable: false,
      valueFormatter: (value) =>
        value ? dayjs(value).format("DD MMM YYYY, HH:mm") : ""
    },

    {
      field: "policyNumber",
      headerName: "Policy",
      filterable: false,
      flex: 1,
    }
  ];

  const actionsColumn = {
    field: "actions",
    headerName: "Actions",
    sortable: false,
    filterable: false,
    flex: 1.5,
    sortable: false,
    filterable: false,
    renderCell: (params) => {
      const isCreated = params.row.status === "Created";

      if (!isCreated) {
        return "Finalized";
      }

      const handleStatusChange = async (status) => {
        try {
          await updateClaimStatus(params.row.id, { status });
          fetchClaims();
        } catch (err) {
          console.error(err);
        }
      };

      if (!isCreated) return null;

      return (
        <Box display="flex" gap={1}>
          <Button
            size="small"
            color="success"
            onClick={() => handleStatusChange(ClaimStatus.Approved)}
          >
            Approve
          </Button>

          <Button
            size="small"
            color="error"
            onClick={() => handleStatusChange(ClaimStatus.Rejected)}
          >
            Reject
          </Button>
        </Box>
      );
    }
  };

  const columns = isEmployee
    ? [...baseColumns, actionsColumn]
    : baseColumns;

  return (
    <Box sx={{ p: 3 }}>
      <Box
        sx={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          mb: 3
        }}
      >
        <Typography variant="h5" fontWeight="bold">
          Claims
        </Typography>

        <Box sx={{ display: "flex", gap: 2 }}>
          <Button
            variant="outlined"
            onClick={() => {
              setOpenFilter(true);
              setDraftFilters(filters);
            }}
          >
            Filters
          </Button>

          {!isEmployee && (
            <Button
              variant="contained"
              onClick={() => setOpenCreate(true)}
            >
              Create Claim
            </Button>
          )
          }

          <Button
            color="error"
            variant="text"
            onClick={logout}
          >
            Logout
          </Button>
        </Box>
      </Box>

      <Box
        sx={{
          backgroundColor: "#fff",
          borderRadius: 2,
          p: 2,
          boxShadow: "0px 2px 8px rgba(0,0,0,0.05)"
        }}
      >
        <DataGrid
          rows={data.items}
          getRowId={(row) => row.id}
          columns={columns}
          loading={loading}
          autoHeight
          paginationMode="server"
          sortingMode="server"
          rowCount={data.totalCount}
          pageSizeOptions={[5, 10, 20]}
          paginationModel={{
            page: pagination.page - 1,
            pageSize: pagination.pageSize
          }}
          onPaginationModelChange={(model) =>
            setPagination({
              page: model.page + 1,
              pageSize: model.pageSize
            })
          }
          onSortModelChange={(model) => {
            if (model[0]) {
              setSorting({
                sortBy: model[0].field,
                sortDirection: model[0].sort
              });
            }
          }}
        />
      </Box>

      {openFilter && (
        <ClaimsFilterDialog
          open={openFilter}
          onClose={() => setOpenFilter(false)}
          filters={draftFilters}
          setFilters={setDraftFilters}
          onApply={() => {
            setFilters(draftFilters);
            setPagination((p) => ({ ...p, page: 1 }));
            setOpenFilter(false);
          }}
        />
      )}

      <Dialog
        open={openCreate}
        onClose={() => setOpenCreate(false)}
        fullWidth
        maxWidth="sm"
      >
        <DialogTitle
          sx={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "center",
            pr: 1
          }}
        >
          Create Claim

          <IconButton
            onClick={() => setOpenCreate(false)}
            sx={{
              color: "grey.500",
              "&:hover": { color: "grey.700" }
            }}
          >
            <CloseIcon />
          </IconButton>
        </DialogTitle>

        <DialogContent sx={{ p: 3 }}>
          <ClaimForm
            onSubmit={async (formData) => {
              await createClaim(formData);
              setOpenCreate(false);
              fetchClaims();
            }}
          />
        </DialogContent>
      </Dialog>

    </Box>
  );
};


export default Claims;