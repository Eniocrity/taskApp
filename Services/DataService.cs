using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using taskApp.Data;

namespace taskApp.Services {

    public interface IDataService {
        //~ User
        Task<AppUser> GetUserByIdAsync(string? id);
        Task<AppUser?> GetCurrentUserAsync();

        //~ Tasks
        Task<List<TaskNode>> GetRootTasksAsync();
        Task<TaskNode?> CreateRootTaskAsync();
        Task<TaskNode?> CreateChildTaskAsync(TaskNode parent);
        Task UpdateTaskAsync(TaskNode task);
        Task LoadTaskChildsAsync(TaskNode task);
        Task AssignUserToTaskAsync(TaskNode task, AppUser user);



        Task UpdateAsync();
    }

    public class DataService(
        ApplicationDbContext        context,
        AuthenticationStateProvider _authenticationStateProvider,
        UserManager<AppUser>        appUserManager
    ) : IDataService {
        private readonly ApplicationDbContext           ctx               = context;
        private readonly AuthenticationStateProvider    authStateProvider = _authenticationStateProvider;
        private readonly UserManager<AppUser>           userManager       = appUserManager;

        #region Users
            public AppUser? User;
            public async Task<AppUser?> GetCurrentUserAsync(){
                if (User != null) return User;
                var authState = await authStateProvider.GetAuthenticationStateAsync();
                var _user = authState.User;
                if (_user.Identity?.IsAuthenticated == true)
                    User = await GetUserByIdAsync(userManager.GetUserId(_user));
                return User;
            }


            public async Task<AppUser> GetUserByIdAsync(string? id){
                return await ctx.Users
                    .Include(u => u.OwnedTasks)
                    .Include(u => u.Tasks)
                    .FirstOrDefaultAsync(u => u.Id == id) 
                    ?? throw new KeyNotFoundException($"Пользователь c id=[{id}] не найден.");
            }
        #endregion

        #region Tasks
            public async Task<List<TaskNode>> GetRootTasksAsync(){
                return await ctx.Tasks
                    .Where(t => t.ParentId == null)
                    .Include(t => t.SubTasks)
                    .ToListAsync();
            }

            public async Task<TaskNode?> CreateRootTaskAsync(){
                await GetCurrentUserAsync();
                if (User == null) return null;

                var newRootTask = new TaskNode();
                
                User.OwnedTasks.Add(newRootTask);
                await ctx.SaveChangesAsync();
                return newRootTask;
            }

            public async Task UpdateTaskAsync(TaskNode task) {
                var _task = await ctx.Tasks.FindAsync(task.Id)
                    ?? throw new KeyNotFoundException($"Ошибка обновления, ключ id=[{task.Id}] не найден.");
                _task.TaskName    = task.TaskName;
                _task.Chaining    = task.Chaining;
                _task.Description = task.Description;
                _task.Status      = task.Status;
                await ctx.SaveChangesAsync();
            }

            public async Task<TaskNode?> CreateChildTaskAsync(TaskNode parent) {
                await GetCurrentUserAsync();
                if (User == null) return null;

                var newTask = new TaskNode();
                User.OwnedTasks.Add(newTask);
                parent.SubTasks.Add(newTask);
                await ctx.SaveChangesAsync();
                return newTask;
            }

            public async Task LoadTaskChildsAsync(TaskNode task) {
                task.SubTasks = await ctx.Tasks
                    .Where(t => t.ParentId == task.Id)
                    .ToListAsync();
            }

            public async Task AssignUserToTaskAsync(TaskNode task, AppUser user) {
                task.AssignedUsers.Add(user);
                user.Tasks.Add(task);
                await ctx.SaveChangesAsync();
            }
        #endregion

        public async Task UpdateAsync(){
            await ctx.SaveChangesAsync();
        }
    }
}