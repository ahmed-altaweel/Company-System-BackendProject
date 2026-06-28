using System.Text;
using Company.DTO;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;

namespace Company.Formatter
{
    public class CsvOutputFormatter : TextOutputFormatter
    {
        public CsvOutputFormatter()
        {
            SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("text/csv"));
            SupportedEncodings.Add(Encoding.UTF8);
            SupportedEncodings.Add(Encoding.Unicode);

        }


        protected override bool CanWriteType(Type? type)
        {
            if (typeof(CompanyDTO).IsAssignableFrom(type) || typeof(IEnumerable<CompanyDTO>).IsAssignableFrom(type))
            {
                return base.CanWriteType(type);
            }
            return false;
        }

        private static void FormatCsv(StringBuilder stringBuilder, CompanyDTO company)
        {
            stringBuilder.AppendLine($"{company.Id},\"{company.Name},\"{company.FullAddress}\"   ");

        }

        public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding encoding)
        {
            var response = context.HttpContext.Response;
            var buffer = new StringBuilder();

            if (context.Object is IEnumerable<CompanyDTO>)
            {
                foreach (var item in (IEnumerable<CompanyDTO>)context.Object)
                {
                    FormatCsv(buffer, item);
                }

            }
            else
            {
                FormatCsv(buffer, ((CompanyDTO)context.Object));
            }
            await response.WriteAsync(buffer.ToString());
        }
    }
}