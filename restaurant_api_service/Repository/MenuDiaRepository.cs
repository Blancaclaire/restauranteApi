
using Microsoft.Data.SqlClient;
using Models;

namespace RestauranteAPI.Repositories
{
    public class MenuDiaRepository : IMenuDiaRepository
    {
        private readonly string _connectionString;

        private readonly IPlatoPrincipalRepository _platoprincipalrepository;
        private readonly IBebidaRepository _bebidarepository;
        private readonly IPostreRepository _postrerepository;

        public MenuDiaRepository(IConfiguration configuration, IPlatoPrincipalRepository platoprincipalrepository, IBebidaRepository bebidarepository, IPostreRepository postrerepository)
        {
            _connectionString = configuration.GetConnectionString("RestauranteDB") ?? "Not found";
            _platoprincipalrepository = platoprincipalrepository;
            _bebidarepository = bebidarepository;
            _postrerepository = postrerepository;
        }


        public async Task<List<MenuDia>> GetAllAsync()
        {
            var menus = new List<MenuDia>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT Id, PlatoPrincipal, Bebida, Postre, Fecha FROM MenuDia";
                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var menu1 = new MenuDia
                            {
                                Id = reader.GetInt32(0),
                                PlatoPrincipal = await _platoprincipalrepository.GetByIdAsync(reader.GetInt32(1)),
                                Bebida = await _bebidarepository.GetByIdAsync(reader.GetInt32(2)),
                                Postre = await _postrerepository.GetByIdAsync(reader.GetInt32(3)),
                                Fecha = reader.GetDateTime(4)
                            };

                            menus.Add(menu1);
                        }
                    }
                }
            }
            return menus;
        }

        public async Task<MenuDia?> GetByIdAsync(int id)
        {
            MenuDia? menu1 = null;

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT Id, PlatoPrincipal, Bebida, Postre, Fecha FROM MenuDia WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            menu1 = new MenuDia
                            {
                                Id = reader.GetInt32(0),
                                PlatoPrincipal = await _platoprincipalrepository.GetByIdAsync(reader.GetInt32(1)),
                                Bebida = await _bebidarepository.GetByIdAsync(reader.GetInt32(2)),
                                Postre = await _postrerepository.GetByIdAsync(reader.GetInt32(3)),
                                Fecha = reader.GetDateTime(4)
                            };
                        }
                    }
                }
                return menu1;
            }
        }

        public async Task AddAsync(MenuDiaCreateDTO menu1)
        {


            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "INSERT INTO MenuDia (PlatoPrincipal, Bebida, Postre) VALUES (@PlatoPrincipal, @Bebida, @Postre)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PlatoPrincipal", menu1.PlatoPrincipalId);
                    command.Parameters.AddWithValue("@Bebida", menu1.BebidaId);
                    command.Parameters.AddWithValue("@Postre", menu1.PostreId);

                    await command.ExecuteNonQueryAsync();
                }
            }


        }

        public async Task UpdateAsync(MenuDia menu1)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "UPDATE MenuDia SET  PlatoPrincipal = @PlatoPrincipal, Bebida = @Bebida, Postre = @Postre, Fecha = @Fecha WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", menu1.Id);
                    command.Parameters.AddWithValue("@PlatoPrincipal", menu1.PlatoPrincipal.Id);
                    command.Parameters.AddWithValue("@Bebida", menu1.Bebida.Id);
                    command.Parameters.AddWithValue("@Postre", menu1.Postre.Id);
                    command.Parameters.AddWithValue("@Fecha", menu1.Fecha);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "DELETE FROM MenuDia WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }


    }

}