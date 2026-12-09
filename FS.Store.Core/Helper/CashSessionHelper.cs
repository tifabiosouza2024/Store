using FS.Store.Core.Exceptions;
using FS.Store.Core.Interfaces;
using FS.Store.Model.Dtos.CashClosing;
using FS.Store.Model.Dtos.CashMovement;
using FS.Store.Model.Entity;
using FS.Store.Model.Enums;
using FS.Store.Model.Extensions;

namespace FS.Store.Core.Helper
{
    public class CashSessionHelper(ICashClosingService cashClosingService
        , ICashRegisterSessionService cashRegisterSessionService
        , ICashMovementService cashMovementService
        , CurrentUserHelper currentUserHelper)
    {
        public async Task CloseSessionAsync(CashClosingDto sessionVM, bool save = false)
        {
            var userId = currentUserHelper.UserId.GetValueOrDefault();
            var session = await cashRegisterSessionService.GetToClose(sessionVM.CashRegisterSessionId);
            ServiceException.ThrowIfNull(session, "Sessão de caixa não localizada para fechamento");
            var closing = session.CashClosing ?? new();

            var movements = await cashMovementService.GetAllByCashSessionIdAsync(sessionVM.CashRegisterSessionId);

            closing.CashAmount = sessionVM.CashAmount;
            closing.ClosedAt = sessionVM.ClosedAt;
            closing.CashRegisterSessionId = sessionVM.CashRegisterSessionId;
            closing.ClosedByUserId = userId;
            closing.TotalCredit = sessionVM.Terminals.Sum(t => t.CreditAmount);
            closing.TotalDebit = sessionVM.Terminals.Sum(t => t.DebitAmount);
            closing.TotalPix = sessionVM.Terminals.Sum(t => t.PixAmount);
            closing.TotalExpenses = movements?.Where(m => m.CashMovementType == CashMovementTypeEnum.Expense).Sum(m => m.Amount) ?? 0;
            closing.TotalWithdrawal = movements?.Where(m => m.CashMovementType == CashMovementTypeEnum.Withdrawal).Sum(m => m.Amount) ?? 0;
            closing.TotalCashInflows = movements?.Where(m => m.CashMovementType == CashMovementTypeEnum.CashInflows).Sum(m => m.Amount) ?? 0;
            closing.SetTotalSalesByCash(session.OpeningAmount);
            closing.Notes = sessionVM.Notes;
            await cashClosingService.AddOrUpdateAsync(closing);

            foreach (var terminal in sessionVM.Terminals)
            {
                if (terminal.CreditAmount == 0 && terminal.DebitAmount == 0 && terminal.PixAmount == 0)
                    continue;
                var t = closing.Terminals?.FirstOrDefault(t => terminal.CashClosingTerminalId != 0 && t.Id == terminal.CashClosingTerminalId);
                if (t == null)
                {
                    closing.Terminals!.Add(new()
                    {
                        Id = terminal.CashClosingTerminalId,
                        CashRegisterSessionId = sessionVM.CashRegisterSessionId,
                        CreatedByUserId = userId,
                        CreditAmount = terminal.CreditAmount,
                        DebitAmount = terminal.DebitAmount,
                        PixAmount = terminal.PixAmount,
                        PaymentTerminalId = terminal.PaymentTerminalId,
                        ClosedAt = sessionVM.ClosedAt,
                        CashClosingId = closing.Id
                    });
                }
                else
                {
                    t.CreditAmount = terminal.CreditAmount;
                    t.DebitAmount = terminal.DebitAmount;
                    t.PixAmount = terminal.PixAmount;
                    t.ClosedAt = sessionVM.ClosedAt;
                }
            }
            await cashClosingService.SaveChangesAsync();
            session!.ClosedByUserId = userId;
            if (!save)
            {
                session.CashRegisterStatus = CashRegisterStatusEnum.Closed;
                session.ClosedAt = sessionVM.ClosedAt;
            }
            session.TotalSales = session.ClosingTotalSales;
            session.OpeningAmount = sessionVM.OpeningAmount;
            await cashRegisterSessionService.SaveChangesAsync();
        }

        public async Task RegisterCashInflows(long cashSessionId, CashMovementDto dto, CashMovementTypeEnum type)
        {
            var userId = currentUserHelper.UserId.GetValueOrDefault();
            var now = DateTime.Now;
            var session = await cashRegisterSessionService.GetToClose(cashSessionId);

            ServiceException.ThrowIfNull(session, "Sessão de caixa não localizada para registro de entrada de dinheiro");

            var cashMovement = new CashMovement
            {
                Amount = dto.Amount,
                Description = dto.Description,
                CashRegisterSessionId = cashSessionId,
                CreatedByUserId = userId,
                OccurredAt = session!.OpenedAt.SetCurrentTimeInDate(),
                CashMovementType = type

            };

            await cashMovementService.AddOrUpdateAsync(cashMovement);
        }

        public async Task Reopen(long? id)
        {
            var cs = await cashRegisterSessionService.FirstOrDefaultAsync(c => c.Id == id && c.OperationId == currentUserHelper.CurrentOperationId
            && c.CashRegisterStatus == CashRegisterStatusEnum.Closed);

            ServiceException.ThrowIfNull(cs, "Sessão de caixa informado não pode ser reaberto ou não existe.");

            cs.CashRegisterStatus = CashRegisterStatusEnum.Open;
            await cashRegisterSessionService.AddOrUpdateAsync(cs);
        }
    }
}
