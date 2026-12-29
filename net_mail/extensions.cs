using kix;
using System;
using System.Linq;
using System.Net.Mail;

namespace ki.net_mail
  {
  static public class extensions
    {

    static public readonly int MAX_RFC_2822_ET_SEQ_EMAIL_LINE_LENGTH = 998;

    static public MailMessage ManageRecipients(this MailMessage mailMessage)
      {
      ReduceOrMakeBlind(mailMessage.To);
      ReduceOrMakeBlind(mailMessage.CC);
      return mailMessage;

      void ReduceOrMakeBlind(MailAddressCollection mailAddressCollection)
        {
        mailAddressCollection.Reduce();
        if (mailAddressCollection.ToString().Length >= MAX_RFC_2822_ET_SEQ_EMAIL_LINE_LENGTH)
          {
          foreach (var recipient in mailAddressCollection)
            {
            mailMessage.Bcc.Add(recipient);
            }
          mailAddressCollection.Clear();
          }
        }

      }

    static private MailAddressCollection Reduce(this MailAddressCollection mailAddressCollection)
      {
      if (mailAddressCollection.Count() > 0)
        {
        var distinctMailAddresses = mailAddressCollection
        .Select(mailAddress => mailAddress.Address)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();
        mailAddressCollection.Clear();
        mailAddressCollection.Add(string.Join(k.COMMA,distinctMailAddresses));
        }
      return mailAddressCollection;
      }

    }
  }
