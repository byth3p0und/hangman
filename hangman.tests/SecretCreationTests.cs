namespace hangman.tests
{
    public class SecretCreationTests
    {
        [Fact]
        public void Secret_cannot_be_created_with_null()
        {
            Assert.Throws<ArgumentNullException>(() => new Secret(null));
        }

        [Fact]
        public void Secret_cannot_be_created_with_empty_string()
        {
            Assert.Throws<ArgumentException>(() => new Secret(string.Empty));
        }

        [Fact]
        public void Secret_cannot_be_created_with_blank_string()
        {
            Assert.Throws<ArgumentException>(() => new Secret(" "));
        }

        [Fact]
        public void Secret_cannot_be_created_with_digit()
        {
            Assert.Throws<ArgumentException>(() => new Secret("3"));
        }

        [Fact]
        public void Secret_cannot_be_created_with_symbol()
        {
            Assert.Throws<ArgumentException>(() => new Secret("$"));
        }

        [Fact]
        public void Secret_cannot_be_created_leading_blank_string()
        {
            Assert.Throws<ArgumentException>(() => new Secret(" G"));
        }

        [Fact]
        public void Secret_cannot_be_created_leading_digit()
        {
            Assert.Throws<ArgumentException>(() => new Secret("3G"));
        }

        [Fact]
        public void Secret_cannot_be_created_leading_symbol()
        {
            Assert.Throws<ArgumentException>(() => new Secret("$G"));
        }

        [Fact]
        public void Secret_cannot_be_created_trailing_blank_string()
        {
            Assert.Throws<ArgumentException>(() => new Secret("G "));
        }

        [Fact]
        public void Secret_cannot_be_created_trailing_digit()
        {
            Assert.Throws<ArgumentException>(() => new Secret("G3"));
        }

        [Fact]
        public void Secret_cannot_be_created_trailing_symbol()
        {
            Assert.Throws<ArgumentException>(() => new Secret("G$"));
        }

        [Fact]
        public void Secret_cannot_be_created_containing_blank_string()
        {
            Assert.Throws<ArgumentException>(() => new Secret("G H"));
        }

        [Fact]
        public void Secret_cannot_be_created_containing_digit()
        {
            Assert.Throws<ArgumentException>(() => new Secret("G3H"));
        }

        [Fact]
        public void Secret_cannot_be_created_containing_symbol()
        {
            Assert.Throws<ArgumentException>(() => new Secret("G$H"));
        }

        [Fact]
        public void Secret_can_be_created_with_letter()
        {
            var sut = new Secret("G");
            Assert.True(true);
        }

        [Fact]
        public void Secret_can_be_created_with_word()
        {
            var sut = new Secret("GH");
            Assert.True(true);
        }
    }
}
