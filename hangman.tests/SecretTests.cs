using System;

namespace hangman.tests
{
    public class SecretTests
    {
        [Fact]
        public void Secret_has_masked_value_length_of_input()
        {
            var sut = new Secret("gideon");
            Assert.Equal(6, sut.MaskedValue.Length);
        }

        [Fact]
        public void Secret_has_masked_value_of_hidden_symbols()
        {
            var sut = new Secret("gideon");
            Assert.DoesNotContain(sut.MaskedValue, x => x != '_');
        }

        [Fact]
        public void Secret_is_not_discovered_initially()
        {
            var sut = new Secret("gideon");
            Assert.False(sut.IsDiscovered);
        }

        [Fact]
        public void Secret_becomes_discovered_after_all_letters_guessed()
        {
            var sut = new Secret("x");
            Assert.Equal(GuessResult.Correct, sut.Guess('x'));
            Assert.True(sut.IsDiscovered);
        }

        [Fact]
        public void Secret_uppercases_input_value_for_masking()
        {
            var sut = new Secret("gIdeOn");
            Assert.Equal("______", sut.MaskedValue);
        }

        [Fact]
        public void Guess_correct_letter_reveals_all_occurrences()
        {
            var sut = new Secret("letter");

            Assert.Equal(GuessResult.Correct, sut.Guess('t'));
            Assert.Equal("__TT__", sut.MaskedValue);
        }

        [Fact]
        public void Guess_lowercase_letter_matches_uppercased_secret()
        {
            var sut = new Secret("A");

            Assert.Equal(GuessResult.Correct, sut.Guess('a'));
            Assert.Equal("A", sut.MaskedValue);
            Assert.True(sut.IsDiscovered);
        }

        [Fact]
        public void Guess_incorrect_letter_does_not_change_masked_value()
        {
            var sut = new Secret("A");

            Assert.Equal(GuessResult.Incorrect, sut.Guess('z'));
            Assert.Equal("_", sut.MaskedValue);
            Assert.False(sut.IsDiscovered);
        }

        [Fact]
        public void Guess_same_letter_twice_returns_already_guessed()
        {
            var sut = new Secret("AB");

            Assert.Equal(GuessResult.Correct, sut.Guess('a'));
            Assert.Equal(GuessResult.AlreadyGuessed, sut.Guess('A'));
        }

        [Fact]
        public void Guess_after_discovered_returns_invalid_state()
        {
            var sut = new Secret("A");

            Assert.Equal(GuessResult.Correct, sut.Guess('a'));
            Assert.True(sut.IsDiscovered);

            Assert.Equal(GuessResult.InvalidState, sut.Guess('b'));
        }

        [Fact]
        public void Guess_non_alphabetical_letter_throws()
        {
            var sut = new Secret("ABC");
            Assert.Throws<ArgumentException>(() => sut.Guess('3'));
        }

        [Fact]
        public void IsDiscovered_requires_guessing_distinct_letters_only()
        {
            var sut = new Secret("AAA");

            Assert.False(sut.IsDiscovered);
            Assert.Equal(GuessResult.Correct, sut.Guess('a'));
            Assert.True(sut.IsDiscovered);
            Assert.Equal("AAA", sut.MaskedValue);
        }

        [Fact]
        public void IsDiscovered_is_false_until_all_distinct_letters_guessed()
        {
            var sut = new Secret("ABA");

            Assert.Equal(GuessResult.Correct, sut.Guess('a'));
            Assert.False(sut.IsDiscovered);
            Assert.Equal("A_A", sut.MaskedValue);

            Assert.Equal(GuessResult.Correct, sut.Guess('b'));
            Assert.True(sut.IsDiscovered);
            Assert.Equal("ABA", sut.MaskedValue);
        }
    }
}
