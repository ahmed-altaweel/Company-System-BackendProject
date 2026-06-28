using System.Reflection;
using Company.Models;


namespace Company.RequestFeauter
{
    public static class RepositoryEmployeeExtentions
    {
        public static IQueryable<Employee> FilterEmployees(this IQueryable<Employee> employees, uint minAge, uint maxAge) =>
            employees.Where(e => minAge <= e.Age && maxAge >= e.Age);

        public static IQueryable<Employee> Search(this IQueryable<Employee> employees, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return employees;
            }
            var lowerCase = searchTerm.Trim().ToLower();
            return employees.Where(e => e.Name.ToLower().Contains(lowerCase));
        }
        /*
        public static IQueryable<Employee> Sort(this IQueryable<Employee> employee,string orderByQuery)
        {
            if (string.IsNullOrEmpty(orderByQuery))
            {
                return employee.OrderBy(e => e.Name);
            }

            var orderParams = orderByQuery.Trim().Split(',');
            var propertyInfos = typeof(Employee).GetProperties(BindingFlags.Public | BindingFlages.Instance);
            var orderQueryBuilder = new StringBuilder();
            foreach(var param in orderParams)
            {
                if (string.IsNullOrWhiteSpace(param))
                    continue;
                var propertFromQueryName = param.Split(" ")[0];
                var objectProperty = propertyInfos.FirstOrDefault(pi =>
                  pi.Name.Equals(propertFromQueryName, StringComparison.InvariantCultureIgnoreCase));
                if (objectProperty is null)
                    continue;
                var direction = param.EndsWith(" desc") ? "descending" : "ascending";
                orderQueryBuilder.Append($"{objectProperty.Name.ToString()} {direction}")

            }

            var orderQuery = orderQueryBuilder.ToString().TrimEnd(',', '');
            if (string.IsNullOrEmpty(orderQuery))
                return employee.OrderBy(e => e.Name);
           return employee.OrderBy(orderQuery);

        }*/
        public static IEnumerable<Employee> Sort(this IEnumerable<Employee> employees, string orderByQuery)
        {
            if (string.IsNullOrWhiteSpace(orderByQuery))
                return employees.OrderBy(e => e.Name);

            var orderParams = orderByQuery.Split(',');
            IOrderedEnumerable<Employee>? result = null;

            foreach (var param in orderParams)
            {
                if (string.IsNullOrWhiteSpace(param)) continue;

                var parts = param.Trim().Split(' ');
                var propName = parts[0];
                var descending = parts.Length > 1 && parts[1].ToLower() == "desc";

                var prop = typeof(Employee).GetProperty(propName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (prop == null) continue;

                result = result == null
                    ? (descending
                        ? employees.OrderByDescending(e => prop.GetValue(e, null))
                        : employees.OrderBy(e => prop.GetValue(e, null)))
                    : (descending
                        ? result.ThenByDescending(e => prop.GetValue(e, null))
                        : result.ThenBy(e => prop.GetValue(e, null)));
            }

            return result ?? employees.OrderBy(e => e.Name);
        }
    }
}
