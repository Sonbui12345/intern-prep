using TodoApp;

var tasks = new List<TaskItem>();
int nextId = 1;

while (true)
{
    Console.WriteLine("\n=== QUAN LY CONG VIEC ===");
    Console.WriteLine("1. Xem danh sach");
    Console.WriteLine("2. Them cong viec");
    Console.WriteLine("3. Danh dau hoan thanh");
    Console.WriteLine("4. Xoa cong viec");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            if (tasks.Count == 0)
            {
                Console.WriteLine("Chua co cong viec nao.");
            }
            else
            {
                foreach (var task in tasks)
                {
                    Console.WriteLine(task);
                }
            }
            break;

        case "2":
            Console.Write("Nhap ten cong viec: ");
            string? title = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Ten cong viec khong duoc de trong!");
                break;
            }
            tasks.Add(new TaskItem { Id = nextId++, Title = title.Trim() });
            Console.WriteLine("Da them!");
            break;

        case "3":
            Console.Write("Nhap Id cong viec da xong: ");
            if (!int.TryParse(Console.ReadLine(), out int doneId))
            {
                Console.WriteLine("Id phai la so!");
                break;
            }

            var taskToDone = tasks.FirstOrDefault(t => t.Id == doneId);
            if (taskToDone == null)
            {
                Console.WriteLine("Khong tim thay cong viec!");
            }
            else
            {
                taskToDone.IsDone = true;
                Console.WriteLine("Da danh dau hoan thanh!");
            }
            break;

        case "4":
            Console.Write("Nhap Id cong viec can xoa: ");
            if (!int.TryParse(Console.ReadLine(), out int deleteId))
            {
                Console.WriteLine("Id phai la so!");
                break;
            }

            var taskToDelete = tasks.FirstOrDefault(t => t.Id == deleteId);
            if (taskToDelete == null)
            {
                Console.WriteLine("Khong tim thay cong viec!");
            }
            else
            {
                tasks.Remove(taskToDelete);
                Console.WriteLine("Da xoa!");
            }
            break;
    }
}