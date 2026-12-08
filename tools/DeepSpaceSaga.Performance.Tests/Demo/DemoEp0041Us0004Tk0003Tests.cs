public sealed class DemoEp0041Us0004Tk0003Tests
{
    [Fact]
    public void Protocol_CoversMandatoryChain_WithOptionalQuestsSkipped()
    {
        var review = DemoPlaytestProtocol.NewOwnerReview(new string('1',40));
        foreach (string id in new[] { "first-job", "dangerous-freight", "captain-and-finale", "optional-skip", "useful-upgrade" })
            Assert.Contains(review.Checks, c => c.Id == id);
    }

    [Fact]
    public void MissingOwnerVerdict_RemainsOpen()
    {
        string sha = new('2',40);
        var review = DemoPlaytestProtocol.NewOwnerReview(sha);
        Assert.Equal("OPEN", DemoPlaytestProtocol.OwnerVerdict(sha, review));
        Assert.Throws<InvalidDataException>(() => DemoPlaytestProtocol.OwnerVerdict(sha, review with { Decision = "PASS" }));
        Assert.Throws<InvalidDataException>(() => DemoPlaytestProtocol.OwnerVerdict(new string('3',40), review));
    }
}
