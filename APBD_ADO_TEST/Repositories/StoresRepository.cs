using APBD_ADO_TEST.DTOs;
using APBD_ADO_TEST.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace APBD_ADO_TEST.Repositories;

public class StoresRepository : IStoresRepository
{
    private readonly string _connectionString;

    public StoresRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
                            ?? throw new InvalidOperationException("No connection string");
    }
    
    public async Task<List<GetStoresResponseDto>> GetAllAsync(string? name)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var storesById = new Dictionary<string, GetStoresResponseDto>();

        var query = """
                    SELECT 
                    s.Code,
                    s.Name,

                    b.Id,
                    b.Title,
                    b.Synopsis,
                    b.BasePrice,

                    g.Name,

                    a.Name,

                    sb.Stock,
                    sb.SellingPrice

                    FROM Stores s
                    LEFT JOIN StoreBooks sb ON sb.StoreCode = s.Code
                    LEFT JOIN Books b ON b.Id = sb.BookId
                    LEFT JOIN Genres g ON g.Id = b.GenreId
                    LEFT JOIN Authors a ON a.Id = b.AuthorId 
                    """;

        if (name != null)
        {
            query += " WHERE s.Name LIKE '%" + name + "%'";
        }
        
        query += " ORDER BY s.Code;";
        await using (var storesCommand = new SqlCommand(query, connection))
        {
            await using var reader = await storesCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var code = reader.GetString(0);

                if (!storesById.TryGetValue(code, out var store))
                {
                    store = new GetStoresResponseDto
                    {
                        code = code,
                        name = reader.GetString(1),
                        books = new List<GetBookResponseDto>()
                    };
                    storesById.Add(code, store);
                }

                if (!reader.IsDBNull(2))
                {
                    store.books.Add(new GetBookResponseDto
                    {
                        id = reader.GetInt32(2),
                        title = reader.GetString(3),
                        synopsis = reader.IsDBNull(4) ? null : reader.GetString(4),
                        basePrice = reader.GetDecimal(5),
                        genre = reader.GetString(6),
                        author =  reader.GetString(7),
                        stock = reader.GetInt32(8),
                        sellingPrice = reader.GetDecimal(9),
                    });
                }
            }
        }

        var result = storesById.Values.ToList();
        return result;
    }
    
    public async Task AddStoreAsync(AddStoreRequestDto dto)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();


        try
        {
            await using (var storeCheck =
                         new SqlCommand("SELECT 1 FROM Stores WHERE Code = @code;", connection, transaction))
            {
                storeCheck.Parameters.AddWithValue("@code", dto.code);
                var exists = await storeCheck.ExecuteScalarAsync();
                if (exists != null) throw new BadRequestException("Store already exists");
            }

            await using (var storeCommand = new SqlCommand("INSERT INTO Stores(Code, Name) VALUES (@code, @name);",
                             connection, transaction))
            {
                storeCommand.Parameters.AddWithValue("@code", dto.code);
                storeCommand.Parameters.AddWithValue("@name", dto.name);

                await storeCommand.ExecuteNonQueryAsync();
            }

            if (dto.books != null)
            {
                foreach (var book in dto.books)
                {
                    await using (var bookCheck =
                                 new SqlCommand("SELECT 1 FROM Books WHERE Id = @id;", connection, transaction))
                    {
                        bookCheck.Parameters.AddWithValue("@id", book.id);

                        var exists = await bookCheck.ExecuteScalarAsync();
                        if (exists == null) throw new NotFoundException("Book not found.");
                    }

                    await using (var storeBookCheck =
                                 new SqlCommand("SELECT 1 FROM  StoreBooks WHERE StoreCode = @code AND BookId = @id;",
                                     connection, transaction))
                    {
                        storeBookCheck.Parameters.AddWithValue("@code", dto.code);
                        storeBookCheck.Parameters.AddWithValue("@id", book.id);

                        var exists = await storeBookCheck.ExecuteScalarAsync();
                        if (exists != null) throw new NotFoundException("Book offer already exists.");
                    }

                    await using (var bookCommand =
                                 new SqlCommand(
                                     "INSERT INTO StoreBooks(BookId, StoreCode, Stock, SellingPrice) VALUES (@id, @code, @stock, @price);",
                                     connection, transaction))
                    {
                        bookCommand.Parameters.AddWithValue("@id", book.id);
                        bookCommand.Parameters.AddWithValue("@code", dto.code);
                        bookCommand.Parameters.AddWithValue("@stock", book.stock);
                        bookCommand.Parameters.AddWithValue("@price", book.sellingPrice);
                        
                        await bookCommand.ExecuteNonQueryAsync();
                    }
                }
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}