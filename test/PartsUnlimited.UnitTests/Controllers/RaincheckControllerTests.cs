// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using PartsUnlimited.Models;
using PartsUnlimited.Queries;
using PartsUnlimited.WebApi;
using System;
using System.Threading.Tasks;
using Xunit;

namespace PartsUnlimited.UnitTests.Controllers
{
    public class RaincheckControllerTests
    {
        [Fact]
        public async Task Post_ValidModel_ReturnsId()
        {
            var query = Substitute.For<IRaincheckQuery>();
            var controller = new RaincheckController(query);
            var raincheck = new Raincheck { ProductId = 1, StoreId = 1, Quantity = 5 };
            
            query.AddAsync(raincheck).Returns(Task.FromResult(123));
            controller.ModelState.Clear();

            var result = await controller.Post(raincheck);

            Assert.Equal(123, result);
        }

        [Fact]
        public async Task Post_InvalidModel_ThrowsException()
        {
            var query = Substitute.For<IRaincheckQuery>();
            var controller = new RaincheckController(query);
            var raincheck = new Raincheck();
            
            controller.ModelState.AddModelError("ProductId", "Required");

            await Assert.ThrowsAsync<ArgumentException>(() => controller.Post(raincheck));
        }

        [Fact]
        public async Task Get_ValidId_ReturnsRaincheck()
        {
            var query = Substitute.For<IRaincheckQuery>();
            var controller = new RaincheckController(query);
            var expectedRaincheck = new Raincheck { RaincheckId = 1 };
            
            query.FindAsync(1).Returns(Task.FromResult(expectedRaincheck));

            var result = await controller.Get(1);

            Assert.Equal(expectedRaincheck, result);
        }
    }
}