using EventEaseSystem.Data;
using EventEaseSystem.Data.Repositories;
using EventEaseSystem.Models;
using EventEaseSystem.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace EventEaseSystem.Services
{
    public class EventTypeService : IEventTypeService
    {
        private readonly IEventTypeRepository _repository;
        private readonly ILogger<EventTypeService> _logger;

        public EventTypeService(IEventTypeRepository repository, ILogger<EventTypeService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<EventType>> GetAllAsync()
        {
            try
            {
                return await _repository.GetAllAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all event types");
                throw;
            }
        }

        public async Task<EventType> GetByIdAsync(int id)
        {
            try
            {
                return await _repository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting event type by ID: {Id}", id);
                throw;
            }
        }

        public async Task AddAsync(EventType eventType)
        {
            try
            {
                await _repository.AddAsync(eventType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding event type: {Name}", eventType.EventTypeName);
                throw;
            }
        }

        public async Task UpdateAsync(EventType eventType)
        {
            try
            {
                await _repository.UpdateAsync(eventType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating event type: {Id}", eventType.EventTypeId);
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting event type: {Id}", id);
                throw;
            }
        }
    }
}