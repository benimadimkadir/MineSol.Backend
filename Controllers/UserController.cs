using Microsoft.AspNetCore.Mvc;
using MineSol.Backend.Interfaces;
using MineSol.Backend.Models;
using MineSol.Backend.Services;

namespace MineSol.Backend.Controllers
{
    [ApiController]
    [Route("api")]
    public class UserController : ControllerBase
    {
        private readonly ISolanaRpcService _solanaRpcService;
        private readonly ISolanaGameReadService _solanaGameReadService;
        private readonly IUserService _userService;
        private readonly ICurrentExpeditionCacheService _cacheService;
        private readonly IReferralService _referralService;
        private readonly ISolPriceCacheService _solPriceCacheService;

        public UserController(ISolanaRpcService solanaRpcService, ISolanaGameReadService solanaGameReadService, IUserService userService, ICurrentExpeditionCacheService cacheService, IReferralService referralService, ISolPriceCacheService solPriceCacheService)
        {
            _solanaRpcService = solanaRpcService;
            _solanaGameReadService = solanaGameReadService;
            _userService = userService;
            _cacheService = cacheService;
            _referralService = referralService;
            _solPriceCacheService = solPriceCacheService;
        }
        //[HttpGet("/Index")]
        //public IActionResult Index()
        //{
        //    return View();
        //}
        [HttpGet("common-data")]
        public IActionResult GetCommonData(CancellationToken cancellationToken)
        {
            //var currentRoundTask = _solanaGameReadService.GetCurrentRoundAccountAsync(cancellationToken);
            //var previousRoundTask = _solanaGameReadService.GetPreviousRoundAccountAsync(cancellationToken);
            //var userData = _solanaGameReadService.GetPreviousRoundAccountAsync(cancellationToken);
            //await Task.WhenAll(currentRoundTask, previousRoundTask);
            //var currentRoundData = await currentRoundTask;
            //var previousRoundData = await previousRoundTask;
            //var result = await _solanaRpcService.GetAccountInfoAsync(publicKey, cancellationToken);
            //var vaultData = result?.Result?.Value?.Data;
            var currentShiftData = _cacheService.GetCurrentShift();
            var previousShiftData = _cacheService.GetPreviousShift();
            ulong expadition = currentShiftData.RoundId;
            var item = _solPriceCacheService.Get();
            decimal solPrice = 0;
            if (item != null) { solPrice = item.Price; }
            var result= new GeneralModel {TotalTreasury= currentShiftData.TotalCollectedLamports, Expadition=expadition,SolUsdcPrice=solPrice};
            return Ok(result);
        }
        [HttpGet("User-data")]
        public async Task<IActionResult> GetUserData(string publicKey, CancellationToken cancellationToken)
        {
            //var checkUser = await _userService.CheckUser(publicKey);
            //var userData = await _solanaGameReadService.GetUserEntryAccountAsync(publicKey,cancellationToken);
            var userData = await _userService.GetUserData(publicKey,cancellationToken);

            
            return Ok(userData);
        }
        [HttpPost("Add-Swing")]
        public async Task<IActionResult> AddSwing(string publicKey, int swingAmount)
        {
            var result = await _userService.AddSwing(publicKey,swingAmount);
            if (result>0){
                return Ok(new AddSwingResponseModel { UserSwingAmount = result});
            }
            return BadRequest();
        }
        [HttpPost("Upgrade-Tool")]
        public async Task<IActionResult> UpgradeTool(string publicKey, int upgradeAmount, string signature)
        {
            var result = await _userService.UpgradeTool(publicKey,upgradeAmount,signature);
            if (!result)
            {
                return BadRequest();
            }
            return Ok();
        }
        [HttpPost("ref")]
        public async Task<IActionResult> Referral(string referrer, string referral)
        {
            var result =await _referralService.NewReferral(referrer,referral);
            if (!result)
            {
                return BadRequest();
            }
            return Ok();
        }
        [HttpPost("check-user")]
        public async Task<IActionResult> CheckUser(string publicKey) {
            var result = await _userService.CheckUser(publicKey);
            return Ok();
        }
        [HttpGet("Upgrade")]
        public async Task<IActionResult> Upgrade(string publicKey, int expectedSteps,int expectedRoundId,string signature)
        {
            //await _userService.VerifyBuyByUserEntryStateAsync(publicKey,expectedSteps,expectedRoundId);
            await _userService.UpgradeTool(publicKey,expectedSteps, signature);
            return Ok();
        }
        [HttpGet("Referral-Rewards")]
        public async Task<IActionResult> GetReferralRewards(string publicKey,int page,int pageSize=5)
        {
            var referralRewardsList = await _userService.GetReferralRewards(publicKey,page,pageSize);
            return Ok(referralRewardsList);
        }

        
    }
}
