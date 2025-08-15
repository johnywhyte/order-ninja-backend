using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace RestaurantManagementApp.Modules.Features.Queue;

public class QueueService : IQueueService
{
    private readonly AppDbContext _dbContext;
    public QueueService(AppDbContext appDbContext)
    {
        _dbContext = appDbContext;
    }
    public async Task<Result<QueueDto>> CreateQueueAsync(CreateQueueDto createQueueDto)
    {
        Result<QueueDto> result;
        try
        {
            bool isDuplicate = await IsQueueDuplicate(
                x => x.CustomerName == createQueueDto.CustomerName
            );
            if (isDuplicate)
            {
                result = Result<QueueDto>.Duplicate("Queue with this customer name already exists.");
                return result;
            }
            
            // select the latest queue number and increment it for the new queue
            // if no queues exist, start with queue number 1
            var latestQueue = await _dbContext.TblQueues
                .OrderByDescending(q => q.QueueNumber)
                .FirstOrDefaultAsync();
            int queueNumber = latestQueue is null ? 1 : latestQueue.QueueNumber + 1;
            var newQueue = await _dbContext.TblQueues.AddAsync(createQueueDto.ToEntity(queueNumber));
            await _dbContext.SaveChangesAsync();

            result = Result<QueueDto>.SaveSuccess(newQueue.Entity.ToDto());
        }
        catch (Exception ex)
        {
            result = Result<QueueDto>.Failure(ex);
        }

        return result;
    }

    public async Task<Result<QueueDto>> UpdateQueueAsync(UpdateQueueDto updateQueueDto)
    {
        Result<QueueDto> result;
        try
        {
            if (updateQueueDto.QueueStatus != QueueStatus.Active.Name)
            {
                return Result<QueueDto>
                    .Failure("Queue status must be 'Active' to update the queue.");
            }
            var queue = await GetSpecificQueue(x => x.Id == updateQueueDto.QueueId);
            if (queue is null)
            {
                return Result<QueueDto>
                    .NotFound("Queue Not Found.");
            }

            bool isDuplicate = await IsQueueDuplicate(
                x => x.CustomerName == updateQueueDto.CustomerName && x.Id != updateQueueDto.QueueId
            );
            if (isDuplicate)
            {
                result = Result<QueueDto>.Duplicate("Menu Item Name already exists.");
                return result;
            }

            var updatedQueue = _dbContext.TblQueues.Update(updateQueueDto.ToEntity(queue));
            await _dbContext.SaveChangesAsync();

            result = Result<QueueDto>.UpdateSuccess(updatedQueue.Entity.ToDto());
        }
        catch (Exception ex)
        {
            result = Result<QueueDto>.Failure(ex);
        }

        return result;
    }
    
    public async Task<Result<QueueDto>> UpdateQueueStatusAsync()
    {
        Result<QueueDto> result;
        try
        {
            var emptyTable = await FindAvailableTable();
            if (emptyTable is null)
            {
                return Result<QueueDto>.Failure("No empty tables available to rotate next queue.");
            }
            
            var nextQueue = await GetNextInLineQueue();
            if (nextQueue is null)
            {
                result = Result<QueueDto>.NotFound("Queue Not Found.");
                return result;
            }
            await ChangeCurrActiveQueueStatusToCompleted();
            var updatedQueue = UpdateNextQueueStatusToActive(nextQueue);
            
            await UpdateTableStatusToTaken(emptyTable);
            await _dbContext.SaveChangesAsync();

            result = Result<QueueDto>.UpdateSuccess(updatedQueue.Result.ToDto());
        }
        catch (Exception ex)
        {
            result = Result<QueueDto>.Failure(ex);
        }

        return result;
    }

    public async Task<Result<QueueDto>> DeleteQueueAsync(Guid queueId)
    {
        Result<QueueDto> result;
        try
        {
            var queue = await GetSpecificQueue(
                x => x.Id == queueId
            );
            if (queue is null)
            {
                result = Result<QueueDto>.NotFound("Queue Not Found.");
                return result;
            }

            var removedQueue = _dbContext.TblQueues.Remove(queue);
            await _dbContext.SaveChangesAsync();

            result = Result<QueueDto>.DeleteSuccess(removedQueue.Entity.ToDto());
        }
        catch (Exception ex)
        {
            result = Result<QueueDto>.Failure(ex);
        }

        return result;
    }

    public async Task<Result<QueueDto>> GetQueueByIdAsync(Guid queueId)
    {
        Result<QueueDto> result;
        try
        {
            var queue = await GetSpecificQueue(x => x.Id == queueId);
            if (queue is null)
            {
                result = Result<QueueDto>.NotFound("Queue Not Found.");
                return result;
            }
            result = Result<QueueDto>.Success(queue.ToDto());
        }
        catch (Exception ex)
        {
            result = Result<QueueDto>.Failure(ex);
        }

        return result;
    }

    public async Task<Result<QueueDto>> GetQueueByCustomerNameAsync(string customerName)
    {
        Result<QueueDto> result;
        try
        {
            var queue = await GetSpecificQueue(x => x.CustomerName == customerName);
            if (queue is null)
            {
                result = Result<QueueDto>.NotFound($"Queue with {customerName} is not fund.");
                return result;
            }
            result = Result<QueueDto>.Success(queue.ToDto());
        }
        catch (Exception ex)
        {
            result = Result<QueueDto>.Failure(ex);
        }

        return result;
    }

    public async Task<Result<IEnumerable<QueueDto>>> GetAllQueuesAsync(QueueStatus? queueStatus)
    {
        Result<IEnumerable<QueueDto>> result;
        try
        {
            IEnumerable<TblQueue> queues;
            if (queueStatus is not null)
            {
                queues = await _dbContext.TblQueues
                    .Where(q => q.QueueStatus == queueStatus.Name)
                    .ToListAsync();
            }
            else
            {
                queues = await _dbContext.TblQueues.ToListAsync();
            }
            if (queues is null || !queues.Any())
            {
                result = Result<IEnumerable<QueueDto>>.NotFound("No queues found.");
                return result;
            }
            var queueDtos = queues.Select(q => q.ToDto());
            result = Result<IEnumerable<QueueDto>>.Success(queueDtos);
        }
        catch (Exception ex)
        {
            result = Result<IEnumerable<QueueDto>>.Failure(ex);
        }

        return result;
    }
    
    private async Task ChangeCurrActiveQueueStatusToCompleted()
    {
        var currActiveQueue = await GetSpecificQueue(
            x => x.QueueStatus == QueueStatus.Active.Name
        );
        if (currActiveQueue is not null)
        {
            currActiveQueue.QueueStatus = QueueStatus.Completed.Name;
            _dbContext.TblQueues.Update(currActiveQueue);
        }
    }

    private async Task<TblQueue> UpdateNextQueueStatusToActive(TblQueue nextQueue)
    {
        nextQueue.QueueStatus = QueueStatus.Active.Name;
        var updatedQueue = _dbContext.TblQueues.Update(nextQueue);
        return updatedQueue.Entity;
    }

    private async Task UpdateTableStatusToTaken(TblTable table)
    {
        table.IsAvailable = TableStatus.Taken.Name;
        _dbContext.TblTables.Update(table);
    }

    private async Task<TblTable?> FindAvailableTable()
    {
        var freeTable = await _dbContext.TblTables
            .Where(t => t.IsAvailable == TableStatus.Available.Name)
            .FirstOrDefaultAsync();
        return freeTable;
    }

    private async Task<TblQueue?> GetNextInLineQueue()
    {
        var queue = await _dbContext.TblQueues
            .Where(q => q.QueueStatus == QueueStatus.InLine.Name)
            .OrderBy(q => q.QueueNumber)
            .FirstOrDefaultAsync();
        return queue;
    }
    
    private async Task<bool> IsQueueDuplicate(
        Expression<Func<TblQueue, bool>> expression
    )
    {
        return await _dbContext.TblQueues.AnyAsync(
            expression
        );
    }

    private async Task<TblQueue?> GetSpecificQueue(
        Expression<Func<TblQueue, bool>> expression
    )
    {
        return await _dbContext.TblQueues.FirstOrDefaultAsync(
            expression
        );
    }
}