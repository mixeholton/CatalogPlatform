using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using Catalog.Domain.Scrum.Events;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Domain.Scrum;

public class WorkItemTests
{
    private static WorkItem CreateItem(string status = "todo", int rank = 0) =>
        WorkItem.Create(
            Guid.NewGuid(),
            null,
            WorkItemType.Story,
            "Implement login",
            "  As a user...  ",
            status,
            WorkItemPriority.Medium,
            5,
            null,
            rank);

    [Fact]
    public void Create_with_valid_input_returns_item_and_raises_WorkItemCreated()
    {
        var item = CreateItem();

        item.Id.Should().NotBeEmpty();
        item.Title.Should().Be("Implement login");
        item.Description.Should().Be("As a user...");
        item.Status.Should().Be("todo");
        item.Type.Should().Be(WorkItemType.Story);
        item.Priority.Should().Be(WorkItemPriority.Medium);
        item.StoryPoints.Should().Be(5);
        item.DomainEvents.Should().ContainSingle(e => e is WorkItemCreated);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_throws_for_blank_title(string? title)
    {
        Action act = () => WorkItem.Create(
            Guid.NewGuid(), null, WorkItemType.Task, title!, "", "todo", WorkItemPriority.Low, null, null, 0);

        act.Should().Throw<DomainException>().WithMessage("*Title*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_throws_for_blank_status(string? status)
    {
        Action act = () => WorkItem.Create(
            Guid.NewGuid(), null, WorkItemType.Task, "Title", "", status!, WorkItemPriority.Low, null, null, 0);

        act.Should().Throw<DomainException>().WithMessage("*Status*");
    }

    [Fact]
    public void Create_throws_for_negative_story_points()
    {
        Action act = () => WorkItem.Create(
            Guid.NewGuid(), null, WorkItemType.Task, "Title", "", "todo", WorkItemPriority.Low, -1, null, 0);

        act.Should().Throw<DomainException>().WithMessage("*Story points*");
    }

    [Fact]
    public void UpdateDetails_updates_fields_and_raises_WorkItemUpdated()
    {
        var item = CreateItem();
        item.ClearDomainEvents();
        var assignee = Guid.NewGuid();
        var backlogId = Guid.NewGuid();

        item.UpdateDetails("New title", "New desc", WorkItemType.Bug, WorkItemPriority.High, 8, assignee, backlogId);

        item.Title.Should().Be("New title");
        item.Description.Should().Be("New desc");
        item.Type.Should().Be(WorkItemType.Bug);
        item.Priority.Should().Be(WorkItemPriority.High);
        item.StoryPoints.Should().Be(8);
        item.AssigneeUserId.Should().Be(assignee);
        item.BacklogId.Should().Be(backlogId);
        item.UpdatedUtc.Should().NotBeNull();
        item.DomainEvents.Should().ContainSingle(e => e is WorkItemUpdated);
    }

    [Fact]
    public void UpdateDetails_throws_for_negative_story_points()
    {
        var item = CreateItem();

        Action act = () => item.UpdateDetails("Title", "", WorkItemType.Task, WorkItemPriority.Low, -3, null, null);

        act.Should().Throw<DomainException>().WithMessage("*Story points*");
    }

    [Fact]
    public void Move_changes_status_and_rank_and_raises_WorkItemMoved()
    {
        var item = CreateItem(status: "todo", rank: 0);
        item.ClearDomainEvents();

        item.Move("in-progress", 2);

        item.Status.Should().Be("in-progress");
        item.Rank.Should().Be(2);
        item.UpdatedUtc.Should().NotBeNull();
        item.DomainEvents.Should().ContainSingle(e => e is WorkItemMoved);

        var moved = item.DomainEvents.OfType<WorkItemMoved>().Single();
        moved.OldStatus.Should().Be("todo");
        moved.NewStatus.Should().Be("in-progress");
        moved.NewRank.Should().Be(2);
    }

    [Fact]
    public void Move_is_noop_when_status_and_rank_unchanged()
    {
        var item = CreateItem(status: "todo", rank: 1);
        item.ClearDomainEvents();

        item.Move("todo", 1);

        item.DomainEvents.Should().BeEmpty();
        item.UpdatedUtc.Should().BeNull();
    }

    [Fact]
    public void Move_throws_for_blank_status()
    {
        var item = CreateItem();

        Action act = () => item.Move("", 0);

        act.Should().Throw<DomainException>().WithMessage("*Status*");
    }

    [Fact]
    public void SetParent_allows_epic_to_parent_story_task_and_bug()
    {
        var story = CreateItem();
        story.ClearDomainEvents();
        var epicId = Guid.NewGuid();

        story.SetParent(epicId, WorkItemType.Epic);

        story.ParentId.Should().Be(epicId);
        story.UpdatedUtc.Should().NotBeNull();
        story.DomainEvents.Should().ContainSingle(e => e is WorkItemReparented);
        var reparented = story.DomainEvents.OfType<WorkItemReparented>().Single();
        reparented.WorkItemId.Should().Be(story.Id);
        reparented.ParentId.Should().Be(epicId);
    }

    [Fact]
    public void SetParent_allows_story_to_parent_task_and_bug()
    {
        var task = WorkItem.Create(Guid.NewGuid(), null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Low, null, null, 0);
        var storyId = Guid.NewGuid();

        task.SetParent(storyId, WorkItemType.Story);

        task.ParentId.Should().Be(storyId);
    }

    [Fact]
    public void SetParent_throws_when_task_or_bug_would_parent_another_item()
    {
        var task = WorkItem.Create(Guid.NewGuid(), null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Low, null, null, 0);

        Action act = () => task.SetParent(Guid.NewGuid(), WorkItemType.Task);

        act.Should().Throw<DomainException>().WithMessage("*cannot be a parent of*");
    }

    [Fact]
    public void SetParent_throws_when_a_story_would_parent_another_story()
    {
        var story = CreateItem();

        Action act = () => story.SetParent(Guid.NewGuid(), WorkItemType.Story);

        act.Should().Throw<DomainException>().WithMessage("*cannot be a parent of*");
    }

    [Fact]
    public void SetParent_throws_for_self_parent()
    {
        var story = CreateItem();

        Action act = () => story.SetParent(story.Id, WorkItemType.Story);

        act.Should().Throw<DomainException>().WithMessage("*own parent*");
    }

    [Fact]
    public void SetParent_is_noop_when_unchanged()
    {
        var story = CreateItem();
        story.ClearDomainEvents();

        story.SetParent(null, null);

        story.DomainEvents.Should().BeEmpty();
        story.UpdatedUtc.Should().BeNull();
    }

    [Fact]
    public void SetParent_to_null_clears_parent_and_raises_event()
    {
        var story = CreateItem();
        story.SetParent(Guid.NewGuid(), WorkItemType.Epic);
        story.ClearDomainEvents();

        story.SetParent(null, null);

        story.ParentId.Should().BeNull();
        story.DomainEvents.Should().ContainSingle(e => e is WorkItemReparented);
    }

    [Fact]
    public void AddCommitLink_adds_link_and_raises_WorkItemCommitLinked()
    {
        var item = CreateItem();
        item.ClearDomainEvents();
        var userId = Guid.NewGuid();

        var linkId = item.AddCommitLink("a1b2c3d", "Fix bug", "https://example.com/commit/a1b2c3d", "Ada", DateTime.UtcNow, userId);

        item.CommitLinks.Should().ContainSingle(c => c.Id == linkId && c.Sha == "a1b2c3d");
        item.UpdatedUtc.Should().NotBeNull();
        item.DomainEvents.Should().ContainSingle(e => e is WorkItemCommitLinked);
        var raised = item.DomainEvents.OfType<WorkItemCommitLinked>().Single();
        raised.WorkItemId.Should().Be(item.Id);
        raised.CommitLinkId.Should().Be(linkId);
        raised.Sha.Should().Be("a1b2c3d");
    }

    [Fact]
    public void RemoveCommitLink_removes_link_and_raises_WorkItemCommitUnlinked()
    {
        var item = CreateItem();
        var linkId = item.AddCommitLink("a1b2c3d", null, null, null, null, Guid.NewGuid());
        item.ClearDomainEvents();

        item.RemoveCommitLink(linkId);

        item.CommitLinks.Should().BeEmpty();
        item.DomainEvents.Should().ContainSingle(e => e is WorkItemCommitUnlinked);
        var raised = item.DomainEvents.OfType<WorkItemCommitUnlinked>().Single();
        raised.WorkItemId.Should().Be(item.Id);
        raised.CommitLinkId.Should().Be(linkId);
    }

    [Fact]
    public void RemoveCommitLink_throws_for_unknown_id()
    {
        var item = CreateItem();

        Action act = () => item.RemoveCommitLink(Guid.NewGuid());

        act.Should().Throw<KeyNotFoundException>();
    }

    [Fact]
    public void SetPercentComplete_sets_value_and_raises_event()
    {
        var item = CreateItem();
        item.ClearDomainEvents();

        item.SetPercentComplete(40);

        item.PercentComplete.Should().Be(40);
        item.UpdatedUtc.Should().NotBeNull();
        item.DomainEvents.Should().ContainSingle(e => e is WorkItemProgressChanged);
        var raised = item.DomainEvents.OfType<WorkItemProgressChanged>().Single();
        raised.WorkItemId.Should().Be(item.Id);
        raised.PercentComplete.Should().Be(40);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void SetPercentComplete_throws_for_out_of_range(int percent)
    {
        var item = CreateItem();

        Action act = () => item.SetPercentComplete(percent);

        act.Should().Throw<DomainException>().WithMessage("*0 and 100*");
    }

    [Fact]
    public void SetPercentComplete_is_noop_when_unchanged()
    {
        var item = CreateItem();
        item.ClearDomainEvents();

        item.SetPercentComplete(0);

        item.DomainEvents.Should().BeEmpty();
        item.UpdatedUtc.Should().BeNull();
    }

    [Fact]
    public void SetSchedule_sets_dates_and_raises_event()
    {
        var item = CreateItem();
        item.ClearDomainEvents();
        var start = DateTime.UtcNow.Date;
        var due = start.AddDays(5);

        item.SetSchedule(start, due);

        item.StartDateUtc.Should().Be(start);
        item.DueDateUtc.Should().Be(due);
        item.UpdatedUtc.Should().NotBeNull();
        item.DomainEvents.Should().ContainSingle(e => e is WorkItemScheduleChanged);
    }

    [Fact]
    public void SetSchedule_throws_when_due_before_start()
    {
        var item = CreateItem();
        var start = DateTime.UtcNow.Date;

        Action act = () => item.SetSchedule(start, start.AddDays(-1));

        act.Should().Throw<DomainException>().WithMessage("*Due date*");
    }

    [Fact]
    public void SetSchedule_is_noop_when_unchanged()
    {
        var item = CreateItem();
        item.ClearDomainEvents();

        item.SetSchedule(null, null);

        item.DomainEvents.Should().BeEmpty();
        item.UpdatedUtc.Should().BeNull();
    }

    [Fact]
    public void SetSprint_sets_value_and_raises_event()
    {
        var item = CreateItem();
        item.ClearDomainEvents();
        var sprintId = Guid.NewGuid();

        item.SetSprint(sprintId);

        item.SprintId.Should().Be(sprintId);
        item.UpdatedUtc.Should().NotBeNull();
        item.DomainEvents.Should().ContainSingle(e => e is WorkItemSprintChanged);
    }

    [Fact]
    public void SetSprint_is_noop_when_unchanged()
    {
        var item = CreateItem();
        item.ClearDomainEvents();

        item.SetSprint(null);

        item.DomainEvents.Should().BeEmpty();
        item.UpdatedUtc.Should().BeNull();
    }

    [Fact]
    public void AddDependency_adds_and_raises_event()
    {
        var item = CreateItem();
        item.ClearDomainEvents();
        var dependsOnId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var depId = item.AddDependency(dependsOnId, userId);

        item.Dependencies.Should().ContainSingle(d => d.Id == depId && d.DependsOnWorkItemId == dependsOnId);
        item.DomainEvents.Should().ContainSingle(e => e is WorkItemDependencyAdded);
        var raised = item.DomainEvents.OfType<WorkItemDependencyAdded>().Single();
        raised.WorkItemId.Should().Be(item.Id);
        raised.DependsOnWorkItemId.Should().Be(dependsOnId);
    }

    [Fact]
    public void AddDependency_throws_for_self_dependency()
    {
        var item = CreateItem();

        Action act = () => item.AddDependency(item.Id, Guid.NewGuid());

        act.Should().Throw<DomainException>().WithMessage("*itself*");
    }

    [Fact]
    public void AddDependency_throws_for_duplicate()
    {
        var item = CreateItem();
        var dependsOnId = Guid.NewGuid();
        item.AddDependency(dependsOnId, Guid.NewGuid());

        Action act = () => item.AddDependency(dependsOnId, Guid.NewGuid());

        act.Should().Throw<DomainException>().WithMessage("*already exists*");
    }

    [Fact]
    public void RemoveDependency_removes_and_raises_event()
    {
        var item = CreateItem();
        var depId = item.AddDependency(Guid.NewGuid(), Guid.NewGuid());
        item.ClearDomainEvents();

        item.RemoveDependency(depId);

        item.Dependencies.Should().BeEmpty();
        item.DomainEvents.Should().ContainSingle(e => e is WorkItemDependencyRemoved);
    }

    [Fact]
    public void RemoveDependency_throws_for_unknown_id()
    {
        var item = CreateItem();

        Action act = () => item.RemoveDependency(Guid.NewGuid());

        act.Should().Throw<KeyNotFoundException>();
    }
}
