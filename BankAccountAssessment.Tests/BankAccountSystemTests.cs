namespace BankAccountAssessment.Tests
{
    public class BankAccountSystemTests
    {

        
        [Fact]
        public void Deposit_ValidAmount_IncreasesBalance()
        {
             BankAccountSystem account1 = new BankAccountSystem("Victor", 500m);

            bool deposit = account1.Deposit(100m);
            
            Assert.True(deposit);
            Assert.Equal(600m, account1.Balance);
        }

        [Theory]
        [InlineData(-100)]
        [InlineData(0)]
        public void Deposit_InvalidAmounts_LeavesBalanceUnchanged(int number)
        {
            BankAccountSystem account1 = new BankAccountSystem("Victor", 500m);
            bool deposit = account1.Deposit(number);
            Assert.False(deposit);
            Assert.Equal(500m, account1.Balance);

        }

        [Theory]
        [InlineData(500)]
        [InlineData(50)]
        public void Withdrawal_ValidAmount_ReducesBalance(int number)
        {
            BankAccountSystem account1 = new BankAccountSystem("Victor", 500m);
            bool withdraw = account1.Withdraw(number);
            Assert.True(withdraw);
            Assert.Equal(500m - number, account1.Balance );

        }

        [Theory]
        [InlineData(-100)]
        [InlineData(600)]
        [InlineData(0)]
        public void Withdrawal_InvalidAmounts_LeavesBalanceUnchanged(int number)
        {
            BankAccountSystem account1 = new BankAccountSystem("Victor", 500m);
            bool withdraw = account1.Withdraw(number);
            Assert.False(withdraw);
            Assert.Equal(500, account1.Balance);

        }
        
 

        [Fact]
        public void Transfer_ValidTransfer_IncreasesBalance()
        {
            BankAccountSystem account1 = new BankAccountSystem("Victor", 500m);
            BankAccountSystem account2 = new BankAccountSystem("Celina", 100m);
            bool transfer = account1.Transfer(account2, 50m);
            Assert.True(transfer);
            Assert.Equal(450m, account1.Balance);
            Assert.Equal(150m, account2.Balance);

        }

        [Theory]
        [InlineData(-100)]
        [InlineData(600)]
        [InlineData(0)]
        public void Transfer_InsufficientFunds_LeavesBalanceUnchanged(int number)
        {
            BankAccountSystem account1 = new BankAccountSystem("Victor", 500m);
            BankAccountSystem account2 = new BankAccountSystem("Celina", 100m);
            bool transfer = account1.Transfer(account2, number);
            Assert.False(transfer);
            Assert.Equal(500m, account1.Balance);
            Assert.Equal(100m, account2.Balance);

        }

        [Fact]
        public void Transfer_TransferToSelf_LeavesBalanceUnchanged()
        {
            BankAccountSystem account1 = new BankAccountSystem("Victor", 500m);
            bool transfer = account1.Transfer(account1, 50m);
            Assert.False(transfer);
            Assert.Equal(500m, account1.Balance);

        }

        [Fact]
        public void Transfer_TransferToNullRecipient_LeavesBalanceUnchanged()
        {
            BankAccountSystem account1 = new BankAccountSystem("Victor", 500m);
            bool transfer = account1.Transfer(null, 50m);
            Assert.False(transfer);
            Assert.Equal(500m, account1.Balance);

        }

        [Fact]
        public void Constructor_NegativeStartingBalance_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BankAccountSystem("Victor", -100m));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]

        public void Constructor_InvalidAccountName_ArgumentException_(string? name)
        {
            Assert.Throws<ArgumentException>(() => new BankAccountSystem(name, 100m));
        }

        [Theory]
        [InlineData("Victor", 0)]
        [InlineData("Celina", 100)]
        [InlineData("Aang", 500)]
        public void Constructor_ValidStartingBalanceAndName_Creates_InputsMatchAccount(string name, int number)
        {
            BankAccountSystem account1 = new BankAccountSystem(name, number);
            Assert.Equal(name, account1.AccountName);
            Assert.Equal(number, account1.Balance);
        }
    }
}
