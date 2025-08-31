using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AthDrawArray
{
    public class MembersItems
    {
        public List<Member> Members { get; private set; }

        public MembersItems()
        {
            Members = new List<Member>();
        }

        public Member? GetMemberById(int id) =>
            Members.FirstOrDefault(m => m.Id == id);

        public List<Member> GetTopLevelMembers() =>
            Members.Where(m => m.ParentId == -1).ToList();

        public List<Member> GetAllMembers() => Members;

        public List<Member> GetMembersByLevel(int level) =>
            Members.Where(m => m.GetLevel() == level).ToList();

        public List<Member> GetMembersByParentId(int parentId) =>
            Members.Where(m => m.ParentId == parentId).ToList();

        public int GetTotalMembersCount() => Members.Count;

        public int GetMaxLevel() =>
            Members.Count == 0 ? -1 : Members.Max(m => m.GetLevel());

        public List<Member> SearchMembersByName(string name) =>
            Members.Where(m => m.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

        public void AddMember(int id, string name, int parentId)
        {
            if (Members.Any(m => m.Id == id))
                throw new ArgumentException($"A member with Id {id} already exists.");
            Members.Add(new Member(id, name, parentId, this));
        }

        public void RemoveMember(int id)
        {
            var member = GetMemberById(id);
            if (member != null)
            {
                // Remove children first
                foreach (var child in member.GetChildren().ToList())
                {
                    RemoveMember(child.Id);
                }
                Members.Remove(member);
            }
        }

        public void ClearMembers() => Members.Clear();

        public void SaveToFile(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Members, options);
            File.WriteAllText(filePath, json);
        }

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"The file {filePath} does not exist.");

            string json = File.ReadAllText(filePath);
            var members = JsonSerializer.Deserialize<List<Member>>(json);
            Members = members ?? new List<Member>();
            foreach (var member in Members)
            {
                member.Parent = this;
            }
        }
        public void PrintAllMembers()
        {
            foreach (var member in Members)
            {
                Console.WriteLine($"Id: {member.Id}, Name: {member.Name}, ParentId: {member.ParentId}, Level: {member.GetLevel()}");
            }
        }
    }

    public class Member
    {
        [JsonIgnore]
        internal MembersItems Parent { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public int ParentId { get; set; }

        public Member() { }

        public Member(int id, string name, int parentId, MembersItems parent)
        {
            Id = id;
            Name = name;
            ParentId = parentId;
            Parent = parent;
        }

        internal int GetLevel()
        {
            int level = 0;
            var current = this;
            while (current.ParentId != -1)
            {
                var parent = Parent?.GetMemberById(current.ParentId);
                if (parent == null) break;
                level++;
                current = parent;
            }
            return level;
        }

        internal List<Member> GetChildren() =>
            Parent?.GetMembersByParentId(Id) ?? new List<Member>();
    }
}
