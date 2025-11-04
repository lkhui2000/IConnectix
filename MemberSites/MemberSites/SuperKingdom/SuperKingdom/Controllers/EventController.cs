using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.Ranking;
using IConnectix.GameCenter.Ranking.Repositories;
using SuperKingdom.Models;
using System;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class EventController : LocalizeController
    {
        public MemberManager MemberManager { get; set; }

        public EventController(MemberManager memberManager)
        {
            this.MemberManager = memberManager;
        }

        // GET: Event
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Error");
        }

        public PartialViewResult WishList(Member member)
        {
            ViewBag.TextSubmit = "我要圆梦";

            return PartialView();
        }

        public PartialViewResult WishSubmit(string i, Member member)
        {
            if (member != null)
            {
                //CHECK WISHLIST EXIST OR NOT
                try
                {
                    RankingManager r = new RankingManager();
                    r.RankingRepository = new RankingRepository();
                    bool a = r.Get_Member_WishListIsExist(member.ID);

                    if (a)
                    {
                        ViewData["returnResult"] = "你已提交过。谢谢你，豪城会助你圆梦";
                    }
                    else
                    {
                        insertWishList(member, i);
                        ViewData["returnResult"] = "谢谢你，豪城会助你圆梦";
                    }
                }
                catch (Exception ex)
                {
                    ViewData["returnResult"] = "谢谢你";
                    ex.LogIt("Check Member Wish List Item Is Exist Failed : " + member.ID);
                }
            }
            return PartialView();
        }

        public PartialViewResult AnonymousWishSubmit()
        {
            ViewData["returnResult"] = "谢谢你，豪城客服会联络您让你了解如何圆梦";
            return PartialView();
        }

        public PartialViewResult WishForm(string i)
        {
            ViewBag.BackgroundCSS = getWishListBg(i);

            WishListEventModel wModel = new WishListEventModel
            {
                wishListItem = getWishListItem(i),
                wishList_Email = string.Empty,
                wishtList_Contact = string.Empty,
                wishtList_Name = string.Empty
            };

            return PartialView(wModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult WishForm(WishListEventModel model)
        {
            //INSER DATA INTO DB
            //Store WishListEventRecord
            try
            {
                RankingManager r = new RankingManager();
                r.RankingRepository = new RankingRepository();
                int returnValue = r.Insert_WishListEvent(Convert.ToInt32(model.wishListItem), model.wishtList_Name, model.wishList_Email, model.wishtList_Contact);
                //ViewData["WishListMsg"] = "成功提交";
            }
            catch (Exception ex)
            {
                ///ViewData["WishListMsg"] = "提交失败";
                ex.LogIt("Insert Wish List Event Failed : " + model.wishListItem + "|" + model.wishtList_Name + "|" + model.wishList_Email + "|" + model.wishtList_Contact);
            }

            return Redirect("/?wl=s");
        }

        private string getWishListBg(string i)
        {
            switch (i)
            {
                case "1":
                    return "landingBgWish_01";

                case "2":
                    return "landingBgWish_02";

                case "3":
                    return "landingBgWish_03";

                case "4":
                    return "landingBgWish_04";

                default:
                    return "landingBgWish_01";
            }
        }

        private string getWishListItem(string j)
        {
            switch (j)
            {
                case "1":
                    return "1";

                case "2":
                    return "2";

                case "3":
                    return "3";

                case "4":
                    return "4";

                default:
                    return "1";
            }
        }

        private void insertWishList(Member member, string wishListItem)
        {
            //Store WishListRecord
            try
            {
                RankingManager r = new RankingManager();
                r.RankingRepository = new RankingRepository();
                int returnValue = r.Insert_Member_WishList(member.ID, Convert.ToInt32(wishListItem), "");
            }
            catch (Exception ex)
            {
                ex.LogIt("Insert Wish List Failed : " + member.ID + "|" + wishListItem);
            }
        }
    }
}