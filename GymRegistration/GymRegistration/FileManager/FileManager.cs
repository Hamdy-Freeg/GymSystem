using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GymRegistration
{
    public class FileManager
    {
        private readonly string filePath;

        public FileManager(string filePath)
        {
            this.filePath = filePath;
        }

        public Member AddMember(string name, Membership membership)
        {
            int nextId = GetNextId();
            Member member = new Member(nextId, name, membership);

            using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
            {
                writer.WriteLine(FormatRecord(member));
            }

            return member;
        }

        public List<Member> GetAllMembers()
        {
            List<Member> members = new List<Member>();
            if (!File.Exists(filePath))
                return members;

            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(fs, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Member member = ParseRecord(line);
                    if (member != null)
                        members.Add(member);
                }
            }

            return members;
        }

        public Member SearchById(int id)
        {
            if (!File.Exists(filePath))
                return null;

            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(fs, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Member member = ParseRecord(line);
                    if (member != null && member.Id == id)
                        return member;
                }
            }

            return null;
        }

        public bool UpdateMember(int id, string newName, Membership newMembership)
        {
            Member updated = new Member(id, newName, newMembership);
            return RewriteWithoutOrUpdate(id, updated);
        }

        public bool DeleteById(int id)
        {
            return RewriteWithoutOrUpdate(id, null);
        }

        private bool RewriteWithoutOrUpdate(int targetId, Member replacement)
        {
            if (!File.Exists(filePath))
                return false;

            string tempPath = filePath + ".tmp";
            bool found = false;

            using (FileStream readFs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(readFs, Encoding.UTF8))
            using (FileStream writeFs = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(writeFs, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Member member = ParseRecord(line);
                    if (member != null && member.Id == targetId)
                    {
                        found = true;
                        if (replacement != null)
                            writer.WriteLine(FormatRecord(replacement));
                    }
                    else if (!string.IsNullOrWhiteSpace(line))
                    {
                        writer.WriteLine(line);
                    }
                }
            }

            if (found)
            {
                File.Delete(filePath);
                File.Move(tempPath, filePath);
            }
            else if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }

            return found;
        }

        private int GetNextId()
        {
            if (!File.Exists(filePath))
                return 1;

            int maxId = 0;
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(fs, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Member member = ParseRecord(line);
                    if (member != null && member.Id > maxId)
                        maxId = member.Id;
                }
            }

            return maxId + 1;
        }

        private static string FormatRecord(Member member)
        {
            return member.Id + "," + member.Name + "," + member.Membership.Name + "," + member.Membership.GetPrice();
        }

        private static Member ParseRecord(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            string[] parts = line.Split(',');
            if (parts.Length < 3)
                return null;

            int id;
            if (!int.TryParse(parts[0].Trim(), out id))
                return null;

            string name = parts[1].Trim();
            string membershipType = parts[2].Trim();

            Membership membership;
            if (membershipType == "Monthly")
                membership = new MonthlyMembership();
            else if (membershipType == "Yearly")
                membership = new YearlyMembership();
            else
                return null;

            return new Member(id, name, membership);
        }
    }
}
