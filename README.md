# SDEV2301 Group Project – Starter Repository

**Fall 2026 (1261) | Module 3 – Blazor Web Application Development**

Welcome to the **SDEV2301 Group Project starter repository**.

This repository is your team's shared workspace for developing the Group Project using **Blazor Web App, Entity Framework Core, .NET 10, and SQL Server 2025**.

> **Important:** This README is not the full project specification.
>
> The official project instructions, requirements, deadlines, and marking rubric are posted on **Brightspace**. You must review the Brightspace specification before beginning.
>
> If any information in this README conflicts with Brightspace, **the official Brightspace specification takes precedence**.

---

## 1. Team Information

Complete this section during your team's first development session.

**Course Section:** OE02

**Group Number:** ____________3__________

**Team Name:** ______________________

**StarTED Domain Cluster:** ___________1___________

### Team Members

| Student Name | GitHub Username | Assigned Entity / Feature |
|---|---|---|
| Ingiya Ngbarazoa | ingiya | Employees |
| Jackie Trinh | jtrinh-3 |  Positions |
| Austin Stratton | mmSerii | Programs |
| | | |

Each student is responsible for their own:

- CRUD page
- Query page
- Interactive page

Update this table as your team finalizes individual responsibilities.

### Team Communication

**Microsoft Teams Group Chat:** __________Teams____________

Use your team chat to coordinate responsibilities, communicate progress, report blockers, and document important decisions.

---

## 2. Official Project Specification

The complete project requirements are available at:

**Brightspace → SDEV2301 → Assessments → Assignments → Group Project – Full Web Application (Module 3)**

The specifications include:

- Functional and page requirements
- Architecture expectations
- Individual and team responsibilities
- GitHub and submission requirements
- Demonstration instructions
- Marking rubric

Refer to Brightspace for the authoritative requirements.

---

## 3. Purpose of This Repository

This is your team's **shared GitHub repository**, created and managed by the instructor under the `NAIT-SDEV2301` organization.

Your team will create the Visual Studio solution and projects, implement the required functionality, and collaborate through GitHub.

**Important:**

- Use one shared solution for the entire team.
- Every member should clone this repository.
- Do not create separate repositories for individual members.
- Do not create separate solutions for each member.
- Do not commit passwords, credentials, or private configuration information.

---

## 4. Expected Project Architecture

Create a Visual Studio solution similar to:

```text
GroupProjectSolution
│
├── GroupProjectSystem (Class Library)
│   ├── Entities
│   ├── DAL
│   │   └── StarTEDContext.cs
│   └── BLL
│
└── GroupProject.BlazorApp
```

You may use your team name or number when naming your solution and projects.

### Required Architecture

Follow the service and EF Core architecture demonstrated in **Lesson 25 – Using EF Core with Blazor**.

```text
Blazor UI
    ↓
BLL Service
    ↓
IDbContextFactory<TContext>
    ↓
EF Core DbContext (DAL)
    ↓
SQL Server (StarTED)
```

Responsibilities:

- **Entities:** Classes reverse-engineered from the StarTED database.
- **DAL:** Contains the reverse-engineered EF Core `DbContext`.
- **BLL:** Contains service classes implementing database operations and business rules using `IDbContextFactory<TContext>`.
- **Blazor UI:** Handles presentation and user interactions, calling BLL services through Dependency Injection.

### Architecture Rules

- Blazor components must not access `DbContext` or `DbSet` directly.
- BLL services must use the `IDbContextFactory<TContext>` pattern taught in Lesson 25.
- Use a short-lived `DbContext` for each database operation.
- Use asynchronous EF Core operations where appropriate.
- Do not introduce separate repository classes, repository interfaces, or additional DAL services.

Use your actual reverse-engineered context name in place of `TContext`.

---

## 5. StarTED Database Setup

The Group Project uses the existing **StarTED SQL Server database**.

Unlike the Code-First example in Lesson 25, your team will use **EF Core reverse engineering (Database-First)** to generate entity classes and the `DbContext`.

Your team should:

1. Restore or connect to the instructor-provided StarTED database.
2. Reverse engineer the entities required for your domain cluster.
3. Place the generated entity classes in `Entities`.
4. Place the generated `DbContext` in `DAL`.
5. Configure the SQL Server connection.
6. Verify the application can retrieve records using the BLL.

**Do not use EF Core migrations to recreate the existing StarTED database.**

### Connection String Security

Each developer may have a different local SQL Server instance.

- Do not hard-code personal SQL Server connection details in C# source files.
- Do not commit passwords or sensitive credentials.
- Use local application configuration or .NET User Secrets as appropriate.
- Document the required connection-string key and general setup procedure without exposing secrets.

Refer to the StarTED Database Setup Guide in Brightspace.

---

## 6. Team Collaboration Expectations

All team members must contribute to the shared GitHub repository.

Expected practices:

- Clone the instructor-provided repository.
- Pull the latest changes before starting new work.
- Commit your work regularly.
- Write meaningful commit messages.
- Coordinate changes to shared files.
- Push completed work so teammates can integrate it.
- Resolve merge conflicts collaboratively.
- Avoid submitting all work through one large final commit.

**Individual contribution matters.**

Your instructor may review:

- Git commit history.
- Files and features implemented.
- Team Class Progress Reports.
- Individual reflections and peer evaluations.
- Your ability to explain your implementation.

The number of commits alone does not determine the quality of your contribution.

### Teams Group Chat and Progress Reports

Your team will use its designated Microsoft Teams group chat for project coordination.

At the end of each scheduled project class, one team member should post a Class Progress Report that summarizes:

1. Work completed.
2. Contributions from each team member.
3. Relevant GitHub progress.
4. Problems or blockers.
5. Planned next steps.

Continue using your group chat outside scheduled classes to coordinate work.

---

## 7. Project Development Milestones

The daytime sections have six guided project classes.

The expected development sequence is:

| Class | Milestone |
|---|---|
| 1 | Project Setup and Architecture |
| 2 | Data Pipeline |
| 3 | Query Pages and Record Selection |
| 4 | CRUD Implementation |
| 5 | Interactive Pages, Integration, and Cleanup |
| 6 | Demonstration and Submission Preparation |

Evening sections may follow an adjusted schedule with fewer, longer guided sessions.

Refer to the **Group Project Development Milestones** guide for your section in Brightspace.

Milestones help your team stay on track. They do not replace the official project requirements.

---

## 8. Getting Started

### Step 1 – Clone the Repository

Accept your GitHub repository invitation.

Clone this repository to your development computer.

All team members should work from the same shared repository.

### Step 2 – Create the Visual Studio Solution

Coordinate with your teammates so that **one member creates the initial solution and project structure**.

Create the solution inside the cloned repository folder, such as:

```text
your-team-repository/
├── README.md
└── src/
    ├── GroupProjectSolution.slnx
    ├── GroupProjectSystem/
    └── GroupProject.BlazorApp/
```

The exact names may differ based on your team.

**Important:** Do not accidentally create your solution in Visual Studio's default `C:\Users\username\source\repos` location instead of the cloned repository.

When creating the solution in Visual Studio, ensure the folder structure is correct and avoid unnecessary nested directories.

### Step 3 – Commit the Initial Solution

After creating the solution and projects:

1. Confirm the solution builds.
2. Commit the solution and project files.
3. Push the changes to GitHub.
4. Have teammates pull the initial solution.

### Step 4 – Configure the Database

Reverse engineer the required StarTED entities and `DbContext`.

Configure the database connection and verify that the application can retrieve data.

### Step 5 – Assign Individual Responsibilities

Confirm which entities and pages each team member will implement.

Update the Team Information section of this README.

---

## 9. Application Setup Instructions

**Your team must update this section before final submission.**

Document how another developer or your instructor can run your application.

Include:

- Required software and .NET version.
- SQL Server and StarTED database setup.
- Required connection-string configuration.
- How to open and build the solution.
- How to run the Blazor Web App.
- Any additional project-specific setup steps.

Do not include personal passwords or sensitive credentials.

---

## 10. Known Issues and Limitations

**Your team must update this section before final submission.**

Document any known problems or limitations in your application.

Examples:

- Features that are incomplete.
- Database operations with known restrictions.
- Validation or UI limitations.
- Special setup requirements.

If there are no known issues, state that clearly.

---

## 11. Demonstration and Submission

Your team must demonstrate the completed application according to the official Group Project specifications.

Be prepared to explain:

- The project overview and domain cluster.
- The required BLL and EF Core architecture.
- CRUD functionality.
- Query functionality.
- Interactive functionality.
- Individual contributions and relevant service methods.

Every team member must participate in explaining their work.

### Required Deliverables

**Team:**

- Shared GitHub repository containing the completed application.
- README with team information, page ownership, setup instructions, and known issues.
- Project demonstration as directed by the instructor.

**Individual:**

- Individual reflection.
- Peer Contribution Evaluation.

See Brightspace for the official submission requirements and deadline.

---

## 12. Questions and Support

If anything is unclear:

1. Review the Group Project specifications in Brightspace.
2. Consult the relevant lesson and milestone guide.
3. Discuss the issue with your teammates.
4. Contact your instructor when additional guidance is needed.

Report technical blockers or significant teamwork problems early rather than waiting until the final project class.
