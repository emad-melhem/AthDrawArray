// See https://aka.ms/new-console-template for more information

using AthDrawArray;

MembersItems membersItems = new MembersItems();
membersItems.LoadFromFile(@"C:\Shared\rep\AthDrawArray\AthDrawArray\json1.json");
membersItems.PrintAllMembers();
