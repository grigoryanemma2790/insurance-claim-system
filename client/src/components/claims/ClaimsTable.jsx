import dayjs from "dayjs";
import { DataGrid } from "@mui/x-data-grid";
import { Box } from "@mui/material";

const ClaimsTable = ({
  data,
  loading,
  pagination,
  setPagination,
  setSorting
}) => {

  const columns = [
    {
      field: "description",
      headerName: "Description",
      width: 200
    },
    {
      field: "status",
      headerName: "Status",
      width: 140,
    },
    {
      field: "amount",
      headerName: "Amount",
      width: 120,
      valueFormatter: (value) => {
        value != null ? `$${value}` : ""
      }

    },
    {
      field: "incidentDate",
      headerName: "Incident Date",
      width: 180,
      valueFormatter: (value) =>
        value
          ? dayjs(value).format("DD MMM YYYY")
          : ""
    },
    {
      field: "createdAt",
      headerName: "Created At",
      width: 200,
      valueFormatter: (value) =>
        value
          ? dayjs(value).format("DD MMM YYYY, HH:mm")
          : ""
    },
    {
      field: "policyNumber",
      headerName: "Policy",
      width: 150
    }
  ];

  return (
    <Box mt={2}>
      <DataGrid
        rows={data.items}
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
        onPaginationModelChange={(model) => {
          setPagination({
            page: model.page + 1,
            pageSize: model.pageSize
          });
        }}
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
  );
};

export default ClaimsTable;