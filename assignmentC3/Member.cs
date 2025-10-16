using System;

public class Member
{
    public int Id { get; set; }
    public string Name { get; set; }
    public MembershipType Membership { get; set; }
    public Date JoinDate { get; set; }

    public Member(int id, string name, MembershipType membership, Date joinDate)
    {
        Id = id;
        Name = name;
        Membership = membership;
        JoinDate = joinDate;
    }

    public override string ToString()
    {
        return $"ID: {Id}, Name: {Name}, Membership: {Membership}, Joined: {JoinDate}";
    }
}

