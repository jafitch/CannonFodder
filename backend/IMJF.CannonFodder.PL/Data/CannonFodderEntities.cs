using IMJF.CannonFodder.PL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.SqlServer.Server;
using System.Security.Cryptography;

namespace IMJF.CannonFodder.PL.Data
{
    public class CannonFodderEntities : DbContext
    {
        Guid[] username = new Guid[4];
        Guid[] shipId = new Guid[6];
        Guid[] shipTypeId = new Guid[6];
        Guid[] gameId = new Guid[4];
        Guid[] shipCoordinates = new Guid[6];
        Guid[] movesId = new Guid[7];

        public virtual DbSet<tblShipType> tblShipTypes { get; set; }
        public virtual DbSet<tblShip> tblShips { get; set; }
        public virtual DbSet<tblUser> tblUsers { get; set; }
        public virtual DbSet<tblGame> tblGames { get; set; }
        public virtual DbSet<tblMove> tblMoves { get; set; }
        public virtual DbSet<tblShipCoordinate> tblShipCoordinates { get; set; }
        public CannonFodderEntities(DbContextOptions<CannonFodderEntities> options) : base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
        }
        public CannonFodderEntities()
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            CreateUsers(modelBuilder);
            CreateShipTypes(modelBuilder);
            CreateGames(modelBuilder);
            CreateMoves(modelBuilder);
            CreateShips(modelBuilder);
            CreateShipCoordinates(modelBuilder);

        }

        private void CreateShipCoordinates(ModelBuilder modelBuilder)
        {
            for(int i = 0; i < shipCoordinates.Length; i++)
                shipCoordinates[i] = Guid.NewGuid();
            modelBuilder.Entity<tblShipCoordinate>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblShipCoordinate_Id");
                entity.ToTable("tblShipCoordinate");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.ShipId)
                    .IsRequired();
                entity.Property(e => e.RowCoord)
                    .IsRequired();
                entity.Property(e => e.ColCoord)
                    .IsRequired();
                entity.Property(e => e.IsHit)
                    .IsRequired();
                entity.HasOne(e => e.Ship)
                    .WithMany()
                    .HasForeignKey(e => e.ShipId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblShipCoordinate_tblShip_ShipId");
            });
            List<tblShipCoordinate> ShipCoordinates = new List<tblShipCoordinate>
            {
                new tblShipCoordinate {Id = shipCoordinates[0], ShipId = shipId[0], RowCoord = 1, ColCoord = 1, IsHit = false},
                new tblShipCoordinate {Id = shipCoordinates[1], ShipId = shipId[1], RowCoord = 2, ColCoord = 2, IsHit = false},
                new tblShipCoordinate {Id = shipCoordinates[2], ShipId = shipId[2], RowCoord = 3, ColCoord = 3, IsHit = false},
                new tblShipCoordinate {Id = shipCoordinates[3], ShipId = shipId[3], RowCoord = 4, ColCoord = 4, IsHit = false},
                new tblShipCoordinate {Id = shipCoordinates[4], ShipId = shipId[4], RowCoord = 5, ColCoord = 5, IsHit = false},
                new tblShipCoordinate {Id = shipCoordinates[5], ShipId = shipId[5], RowCoord = 1, ColCoord = 2, IsHit = false}
            };
            modelBuilder.Entity<tblShipCoordinate>().HasData(ShipCoordinates);
        }

        private void CreateShips(ModelBuilder modelBuilder)
        {
            for(int i = 0; i < shipId.Length; i++)
                shipId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblShip>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblShip_Id");
                entity.ToTable("tblShip");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.ShipTypeId)
                    .IsRequired();
                entity.Property(e => e.UserId)
                    .IsRequired();
                entity.Property(e => e.GameId)
                    .IsRequired();
                entity.Property(e => e.IsSunk)
                    .IsRequired();
                entity.HasOne(e => e.ShipType)
                    .WithMany()
                    .HasForeignKey(e => e.ShipTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblShip_tblShipType_ShipTypeId");
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblShip_tblUser_UserId");
                entity.HasOne(e => e.Game)
                    .WithMany()
                    .HasForeignKey(e => e.GameId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblShip_tblGame_GameId");

            });
            List<tblShip> Ships = new List<tblShip>
            {
                new tblShip {Id = shipId[0], ShipTypeId = shipTypeId[0], UserId = username[0], GameId = gameId[0], IsSunk = false},
                new tblShip {Id = shipId[1], ShipTypeId = shipTypeId[1], UserId = username[1], GameId = gameId[1], IsSunk = false},
                new tblShip {Id = shipId[2], ShipTypeId = shipTypeId[2], UserId = username[2], GameId = gameId[2], IsSunk = false},
                new tblShip {Id = shipId[3], ShipTypeId = shipTypeId[3], UserId = username[3], GameId = gameId[3], IsSunk = false},
                new tblShip {Id = shipId[4], ShipTypeId = shipTypeId[4], UserId = username[0], GameId = gameId[0], IsSunk = false},
                new tblShip {Id = shipId[5], ShipTypeId = shipTypeId[5], UserId = username[1], GameId = gameId[1], IsSunk = false}
            };
            modelBuilder.Entity<tblShip>().HasData(Ships);
        }

        private void CreateMoves(ModelBuilder modelBuilder)
        { 
            for (int i = 0; i < movesId.Length; i++)
                movesId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblMove>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblMove_Id");
                entity.ToTable("tblMove");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.GameId)
                    .IsRequired();
                entity.Property(e => e.AttackUserId)
                    .IsRequired();
                entity.Property(e => e.RowCoord)
                    .IsRequired();
                entity.Property(e => e.ColCoord)
                    .IsRequired();
                entity.Property(e => e.Result)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode();
                entity.HasOne(e => e.Game)
                    .WithMany()
                    .HasForeignKey(e => e.GameId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblMove_tblGame_GameId");
                entity.HasOne(e => e.AttackUser)
                    .WithMany()
                    .HasForeignKey(e => e.AttackUserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblMove_tblUser_AttackUserId");
            });
            List<tblMove> Moves = new List<tblMove>
            {
                new tblMove {Id = movesId[0], GameId = gameId[0], AttackUserId = username[0], RowCoord = 1, ColCoord = 1, Result = "Miss"},
                new tblMove {Id = movesId[1], GameId = gameId[0], AttackUserId = username[1], RowCoord = 2, ColCoord = 2, Result = "Hit"},
                new tblMove {Id = movesId[2], GameId = gameId[1], AttackUserId = username[1], RowCoord = 3, ColCoord = 3, Result = "Miss"},
                new tblMove {Id = movesId[3], GameId = gameId[1], AttackUserId = username[2], RowCoord = 4, ColCoord = 4, Result = "Hit"},
                new tblMove {Id = movesId[4], GameId = gameId[2], AttackUserId = username[2], RowCoord = 5, ColCoord = 5, Result = "Miss"},
                new tblMove {Id = movesId[5], GameId = gameId[3], AttackUserId = username[2], RowCoord = 5, ColCoord = 5, Result = "Hit"},
                new tblMove {Id = movesId[6], GameId = gameId[3], AttackUserId = username[2], RowCoord = 5, ColCoord = 5, Result = "Miss"}

            };
            modelBuilder.Entity<tblMove>().HasData(Moves);
        }

        private void CreateGames(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < gameId.Length; i++)
                gameId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblGame>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblGame_Id");
                entity.ToTable("tblGame");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.User1Id)
                    .IsRequired();
                entity.Property(e => e.User2Id)
                    .IsRequired(false);
                entity.Property(e => e.User1Turn)
                    .IsRequired();
                entity.Property(e => e.WinnerId)
                    .IsRequired(false);
                entity.Property(e=>e.GameState)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false);
                entity.Property(e=>e.StartedAt)
                    .IsRequired();
                entity.Property(e => e.EndedAt)
                    .IsRequired(false);
                entity.HasOne(e => e.User1)
                    .WithMany()
                    .HasForeignKey(e => e.User1Id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblGame_tblUser_User1Id");
                entity.HasOne(e => e.User2)
                    .WithMany()
                    .HasForeignKey(e => e.User2Id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblGame_tblUser_User2Id");
                entity.HasOne(e => e.Winner)
                    .WithMany()
                    .IsRequired(false)
                    .HasForeignKey(e => e.WinnerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblGame_tblUser_WinnerId");
            });
            List<tblGame> Games = new List<tblGame>
            {
                new tblGame {Id = gameId[0], User1Id = username[0], User2Id = null, User1Turn = true, WinnerId = null, GameState = "Joinable", StartedAt = DateTime.Now, EndedAt = null},
                new tblGame {Id = gameId[1], User1Id = username[1], User2Id = username[2], User1Turn = false, WinnerId = null, GameState = "Done", StartedAt = DateTime.Parse("2023-10-01 12:00:00"), EndedAt =DateTime.Parse("2023-10-01 13:00:00")},
                new tblGame {Id = gameId[2], User1Id = username[2], User2Id = username[3], User1Turn = true, WinnerId = null, GameState = "In Progress", StartedAt = DateTime.Now, EndedAt = null},
                new tblGame {Id = gameId[3], User1Id = username[3], User2Id = username[0], User1Turn = false, WinnerId = null, GameState = "In Progress", StartedAt = DateTime.Now, EndedAt = null}
            };
            modelBuilder.Entity<tblGame>().HasData(Games);
        }

        private void CreateShipTypes(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < shipTypeId.Length; i++)
                shipTypeId[i] = Guid.NewGuid();


            modelBuilder.Entity<tblShipType>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblShipType_Id");

                entity.ToTable("tblShipType");

                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Size)
                    .IsRequired();
                    
            });

            List<tblShipType> ShipTypes = new List<tblShipType>
            {
                new tblShipType {Id = shipTypeId[0], Name = "Cutlass", Size = 2},
                new tblShipType {Id = shipTypeId[1], Name = "Sea Serpent", Size = 3},
                new tblShipType {Id = shipTypeId[2], Name = "Reaper", Size = 3},
                new tblShipType {Id = shipTypeId[3], Name = "Iron Maiden", Size = 4},
                new tblShipType {Id = shipTypeId[4], Name = "Dread Kraken", Size = 5},
                new tblShipType {Id = shipTypeId[5], Name = "Other", Size = -1}
            };
            modelBuilder.Entity<tblShipType>().HasData(ShipTypes);
        }

        private void CreateUsers(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < username.Length; i++)
            {
                username[i] = Guid.NewGuid();
            }

            modelBuilder.Entity<tblUser>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblUser_Id");

                entity.ToTable("tblUser");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(28)
                    .IsUnicode(false);
                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false);
            });
            modelBuilder.Entity<tblUser>().HasData(new tblUser
            {
                Id = username[0],
                Username = "jfitch",
                Password = GetHash("pudding")
            });
            modelBuilder.Entity<tblUser>().HasData(new tblUser
            {
                Id = username[1],
                Username = "imccurdie",
                Password = GetHash("maple")
            });
            modelBuilder.Entity<tblUser>().HasData(new tblUser
            {
                Id = username[2],
                Username = "bfoote",
                Password = GetHash("maple")
            });

            modelBuilder.Entity<tblUser>().HasData(new tblUser
            {
                Id = username[3],
                Username = "Other",
                Password = GetHash("Other")
            });
            
        }
        private static string GetHash(string Password)
        {
            var hasher = SHA1.Create();
            var hashbytes = System.Text.Encoding.UTF8.GetBytes(Password);
            return Convert.ToBase64String(hasher.ComputeHash(hashbytes));

        }

    }
} 
