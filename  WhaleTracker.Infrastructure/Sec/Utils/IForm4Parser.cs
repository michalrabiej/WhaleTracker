namespace WhaleTracker.Infrastructure.Sec.Utils;

using Models;
using Domain.Transaction;

public interface IForm4Parser
{
    List<Transaction> ParseForm4Xml(string xmlContent, Form4Filing? filing);
}