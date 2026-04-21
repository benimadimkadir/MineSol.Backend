using Microsoft.AspNetCore.Mvc;
using MineSol.Backend.Dtos;
using MineSol.Backend.Interfaces;
namespace MineSol.Backend.Controllers
{


    [ApiController]
    [Route("api/rewards")]
    public sealed class RewardsController : ControllerBase
    {
        private readonly IRewardWithdrawService _rewardWithdrawService;

        public RewardsController(IRewardWithdrawService rewardWithdrawService)
        {
            _rewardWithdrawService = rewardWithdrawService;
        }

        [HttpPost("free-withdraw-message")]
        public async Task<ActionResult<CreateFreeRewardWithdrawResponse>> CreateFreeWithdrawMessage(
            [FromBody]CreateFreeRewardWithdrawRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _rewardWithdrawService.CreateFreeRewardWithdrawAsync(
                request.UserPublicKey,
                cancellationToken);

            return Ok(result);
        }
        [HttpPost("withdraw-signature")]
        public async Task<IActionResult> AddWithdrawSignature(string publicKey,ulong claimId,string signature)
        {
            var result = await _rewardWithdrawService.AddWithdrawSignature(publicKey,claimId,signature);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }
        [HttpPost("withdraw-broadcasted")]
        public async Task<IActionResult> WithdrawBroadcasted([FromBody] MarkWithdrawBroadcastedRequest request)
        {
            await _rewardWithdrawService.MarkWithdrawBroadcastedAsync(request.PublicKey, request.ClaimId, request.TransactionSignature, request.LastValidBlockHeight);
            return Ok();
        }

    }
}
