using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Data.SqlClient;

namespace HOTEL_M
{
    class function
    {
        protected SqlConnection GetConnection()
        {
            // Keep the connection creation centralized. Caller should open/close or use using when needed.
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = @"Data Source=localhost;Initial Catalog=AddRoom;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=""SQL Server Management Studio"";Command Timeout=0";
            return conn;
        }

        // Expose the connection string so other classes can create their own connections
        public string GetConnectionString()
        {
            return @"Data Source=localhost;Initial Catalog=AddRoom;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=""SQL Server Management Studio"";Command Timeout=0";
        }

        public DataSet GetData(string query) // get data from database
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandText = query;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void SetData(string query, string message) // insert, update, delete
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = query;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("'" + message + "'", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void InsertRoomInfo(int number, string type, string bed, decimal price)
        {
            // Insert a room and allow inserting an explicit value for the identity column
            // when the UI provides a room number. This uses SET IDENTITY_INSERT ON/OFF
            // in the same connection so SQL Server will accept the explicit identity value.
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                // Run the IDENTITY_INSERT and INSERT in the same batch/connection.
                cmd.CommandText = @"SET IDENTITY_INSERT dbo.room_info ON;
INSERT INTO dbo.room_info ([Room Number],[Room Type],Bed,Price) VALUES (@number, @type, @bed, @price);
SET IDENTITY_INSERT dbo.room_info OFF;";
                cmd.Parameters.AddWithValue("@number", number);
                cmd.Parameters.AddWithValue("@type", type ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@bed", bed ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@price", price);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public SqlDataReader getForCombo(string query)
        {
            // Return a DataReader that will close the connection when disposed by the caller.
            var con = GetConnection();
            var cmd = new SqlCommand(query, con);
            con.Open();
            var sdr = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            return sdr;
        }

        // Ensure the customer table exists and insert a customer record while marking the room booked.
        public void InsertCustomerAndBookRoom(
            string name,
            string mobile,
            string nationality,
            string gender,
            string dob,
            string idProof,
            string address,
            string checkIn,
            string RoomNo,
            string RoomType,
            string Bed,
            decimal Price)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                // Create table if it does not exist (adjust columns as needed for your schema)
                string ensureTableSql = @"IF OBJECT_ID('dbo.customer','U') IS NULL
BEGIN
    CREATE TABLE dbo.customer (
        CustomerId INT IDENTITY(1,1) PRIMARY KEY,
        cname NVARCHAR(100) NOT NULL,
        mobile NVARCHAR(50) NULL,
        nationality NVARCHAR(50) NULL,
        gender NVARCHAR(20) NULL,
        dob NVARCHAR(50) NULL,
        idproof NVARCHAR(100) NULL,
        addres NVARCHAR(250) NULL,
        checkin NVARCHAR(50) NULL,
        RoomNo NVARCHAR(50) NULL,
        RoomType NVARCHAR(50) NULL,
        Bed NVARCHAR(50) NULL,
        Price DECIMAL(18,2) NULL
    )
END";

                using (var ensureCmd = conn.CreateCommand())
                {
                    ensureCmd.CommandText = ensureTableSql;
                    ensureCmd.ExecuteNonQuery();
                }

                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (var insertCmd = conn.CreateCommand())
                        {
                            insertCmd.Transaction = tran;
                            insertCmd.CommandText = @"INSERT INTO dbo.customer (cname, mobile, nationality, gender, dob, idproof, addres, checkin, RoomNo, RoomType, Bed, Price)
VALUES (@cname, @mobile, @nationality, @gender, @dob, @idproof, @addres, @checkin, @RoomNo, @RoomType, @Bed, @Price)";
                            insertCmd.Parameters.AddWithValue("@cname", (object)name ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@mobile", (object)mobile ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@nationality", (object)nationality ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@gender", (object)gender ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@dob", (object)dob ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@idproof", (object)idProof ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@addres", (object)address ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@checkin", (object)checkIn ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@RoomNo", (object)RoomNo ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@RoomType", (object)RoomType ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@Bed", (object)Bed ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@Price", Price);
                            insertCmd.ExecuteNonQuery();
                        }

                        using (var updateCmd = conn.CreateCommand())
                        {
                            updateCmd.Transaction = tran;
                            updateCmd.CommandText = "UPDATE dbo.room_info SET Booked = 'Yes' WHERE [Room Number] = @RoomNo";
                            updateCmd.Parameters.AddWithValue("@RoomNo", RoomNo);
                            updateCmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        try { tran.Rollback(); } catch { }
                        MessageBox.Show("Error allocating room: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        throw;
                    }
                }
            }

        }
        // Insert a single customer and associate multiple room bookings to that customer.
        public void InsertCustomerWithRooms(
            string name,
            string mobile,
            string nationality,
            string gender,
            string dob,
            string idProof,
            string address,
            string checkIn,
            List<string> roomNumbers)
        {
            if (roomNumbers == null || roomNumbers.Count == 0)
                throw new ArgumentException("At least one room must be selected.", nameof(roomNumbers));

            using (var conn = GetConnection())
            {
                conn.Open();

                // Ensure customer table exists
                string ensureCustomerSql = @"IF OBJECT_ID('dbo.customer','U') IS NULL
BEGIN
    CREATE TABLE dbo.customer (
        CustomerId INT IDENTITY(1,1) PRIMARY KEY,
        cname NVARCHAR(100) NOT NULL,
        mobile NVARCHAR(50) NULL,
        nationality NVARCHAR(50) NULL,
        gender NVARCHAR(20) NULL,
        dob NVARCHAR(50) NULL,
        idproof NVARCHAR(100) NULL,
        addres NVARCHAR(250) NULL,
        checkin NVARCHAR(50) NULL
    )
END";

                using (var ensureCmd = conn.CreateCommand())
                {
                    ensureCmd.CommandText = ensureCustomerSql;
                    ensureCmd.ExecuteNonQuery();
                }

                // Ensure customer_room mapping table exists
                string ensureMappingSql = @"IF OBJECT_ID('dbo.customer_room','U') IS NULL
BEGIN
    CREATE TABLE dbo.customer_room (
        CustomerRoomId INT IDENTITY(1,1) PRIMARY KEY,
        CustomerId INT NOT NULL,
        RoomNo NVARCHAR(50) NULL,
        RoomType NVARCHAR(50) NULL,
        Bed NVARCHAR(50) NULL,
        Price DECIMAL(18,2) NULL,
        CONSTRAINT FK_customer_room_customer FOREIGN KEY (CustomerId) REFERENCES dbo.customer(CustomerId)
    )
END";

                using (var ensureCmd = conn.CreateCommand())
                {
                    ensureCmd.CommandText = ensureMappingSql;
                    ensureCmd.ExecuteNonQuery();
                }

                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        int customerId;
                        using (var insertCmd = conn.CreateCommand())
                        {
                            insertCmd.Transaction = tran;
                            insertCmd.CommandText = @"INSERT INTO dbo.customer (cname, mobile, nationality, gender, dob, idproof, addres, checkin)
VALUES (@cname, @mobile, @nationality, @gender, @dob, @idproof, @addres, @checkin);
SELECT SCOPE_IDENTITY();";
                            insertCmd.Parameters.AddWithValue("@cname", (object)name ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@mobile", (object)mobile ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@nationality", (object)nationality ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@gender", (object)gender ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@dob", (object)dob ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@idproof", (object)idProof ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@addres", (object)address ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@checkin", (object)checkIn ?? DBNull.Value);
                            customerId = Convert.ToInt32(insertCmd.ExecuteScalar());
                        }

                        // For each selected room, insert mapping and mark room as booked
                        foreach (var roomNo in roomNumbers)
                        {
                            // get room details
                            using (var getCmd = conn.CreateCommand())
                            {
                                getCmd.Transaction = tran;
                                getCmd.CommandText = "SELECT [Room Type], Bed, Price FROM dbo.room_info WHERE [Room Number] = @roomNo";
                                getCmd.Parameters.AddWithValue("@roomNo", roomNo);
                                using (var rdr = getCmd.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        var roomType = rdr[0] == DBNull.Value ? null : rdr[0].ToString();
                                        var bed = rdr[1] == DBNull.Value ? null : rdr[1].ToString();
                                        decimal price = rdr[2] == DBNull.Value ? 0m : Convert.ToDecimal(rdr[2]);
                                        rdr.Close();

                                        using (var mapCmd = conn.CreateCommand())
                                        {
                                            mapCmd.Transaction = tran;
                                            mapCmd.CommandText = @"INSERT INTO dbo.customer_room (CustomerId, RoomNo, RoomType, Bed, Price)
VALUES (@cid, @roomNo, @roomType, @bed, @price)";
                                            mapCmd.Parameters.AddWithValue("@cid", customerId);
                                            mapCmd.Parameters.AddWithValue("@roomNo", roomNo ?? (object)DBNull.Value);
                                            mapCmd.Parameters.AddWithValue("@roomType", roomType ?? (object)DBNull.Value);
                                            mapCmd.Parameters.AddWithValue("@bed", bed ?? (object)DBNull.Value);
                                            mapCmd.Parameters.AddWithValue("@price", price);
                                            mapCmd.ExecuteNonQuery();
                                        }

                                        using (var upd = conn.CreateCommand())
                                        {
                                            upd.Transaction = tran;
                                            upd.CommandText = "UPDATE dbo.room_info SET Booked = 'Yes' WHERE [Room Number] = @roomNo";
                                            upd.Parameters.AddWithValue("@roomNo", roomNo);
                                            upd.ExecuteNonQuery();
                                        }
                                    }
                                    else
                                    {
                                        rdr.Close();
                                        throw new Exception("Room " + roomNo + " not found.");
                                    }
                                }
                            }
                        }

                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        try { tran.Rollback(); } catch { }
                        MessageBox.Show("Error allocating rooms: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        throw;
                    }
                }
            }
        }

        public static void TestSqlConnection(string connStr)
        {
            try
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(connStr);
                conn.Open();
                MessageBox.Show("Connected OK: " + conn.DataSource);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message + "\\n" + ex.InnerException?.Message);
            }
        }
    }
}
