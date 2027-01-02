using System;
using System.Reflection;
using NUnit.Framework;

namespace Runestone.AesirArchitecture.Tests.Editor
{
    /// <summary>
    /// 锁定 Context 注册权限收窄的 API 边界：注册只在派生类内部可见，查询仍为公开契约。
    /// </summary>
    public class ContextRegistrationBoundaryTests
    {
        [Test]
        public void IContext_ExposesNoRegistrationMethods()
        {
            var flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
            var names = Array.ConvertAll(typeof(IContext).GetMethods(flags), m => m.Name);

            CollectionAssert.DoesNotContain(names, "RegisterModel");
            CollectionAssert.DoesNotContain(names, "RegisterService");
            CollectionAssert.Contains(names, "GetModel");
            CollectionAssert.Contains(names, "GetService");
        }

        [Test]
        public void AbstractContext_RegistrationMethodsAreProtected()
        {
            var type = typeof(AbstractContext<TestBoundaryContext>);
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

            foreach (var name in new[] { "RegisterModel", "RegisterService" })
            {
                var method = type.GetMethod(name, flags);
                Assert.IsNotNull(method, $"{name} 应存在");
                Assert.IsTrue(method.IsFamily, $"{name} 应为 protected，不得公开给外部装配");
                Assert.IsFalse(method.IsPublic, $"{name} 不得为 public");
            }
        }

        class TestBoundaryContext : AbstractContext<TestBoundaryContext>
        {
            protected override void Configure() { }
        }
    }
}
