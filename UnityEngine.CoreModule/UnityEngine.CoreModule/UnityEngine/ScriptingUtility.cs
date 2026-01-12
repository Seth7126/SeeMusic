using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200059E RID: 1438
	public class ScriptingUtility : Object
	{
		// Token: 0x06001DC4 RID: 7620 RVA: 0x0005F8D4 File Offset: 0x0005DAD4
		[CallerCount(0)]
		public unsafe static bool IsManagedCodeWorking()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingUtility.NativeMethodInfoPtr_IsManagedCodeWorking_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x0005F915 File Offset: 0x0005DB15
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptingUtility()
		{
			Il2CppClassPointerStore<ScriptingUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ScriptingUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingUtility>.NativeClassPtr);
			ScriptingUtility.NativeMethodInfoPtr_IsManagedCodeWorking_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingUtility>.NativeClassPtr, 100665481);
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x000039F2 File Offset: 0x00001BF2
		public ScriptingUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012A9 RID: 4777
		private static readonly IntPtr NativeMethodInfoPtr_IsManagedCodeWorking_Private_Static_Boolean_0;

		// Token: 0x0200059F RID: 1439
		[StructLayout(2)]
		public struct TestClass
		{
			// Token: 0x06001DC7 RID: 7623 RVA: 0x0005F94E File Offset: 0x0005DB4E
			// Note: this type is marked as 'beforefieldinit'.
			static TestClass()
			{
				Il2CppClassPointerStore<ScriptingUtility.TestClass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptingUtility>.NativeClassPtr, "TestClass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingUtility.TestClass>.NativeClassPtr);
				ScriptingUtility.TestClass.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingUtility.TestClass>.NativeClassPtr, "value");
			}

			// Token: 0x06001DC8 RID: 7624 RVA: 0x0005F982 File Offset: 0x0005DB82
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ScriptingUtility.TestClass>.NativeClassPtr, ref this));
			}

			// Token: 0x040012AA RID: 4778
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x040012AB RID: 4779
			[FieldOffset(0)]
			public int value;
		}
	}
}
