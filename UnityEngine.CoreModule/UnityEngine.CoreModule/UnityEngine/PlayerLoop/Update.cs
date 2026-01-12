using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.PlayerLoop
{
	// Token: 0x020007A8 RID: 1960
	[StructLayout(2)]
	public struct Update
	{
		// Token: 0x060028BA RID: 10426 RVA: 0x00081730 File Offset: 0x0007F930
		// Note: this type is marked as 'beforefieldinit'.
		static Update()
		{
			Il2CppClassPointerStore<Update>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.PlayerLoop", "Update");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Update>.NativeClassPtr);
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x00081755 File Offset: 0x0007F955
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Update>.NativeClassPtr, ref this));
		}

		// Token: 0x020007A9 RID: 1961
		[StructLayout(2)]
		public struct ScriptRunBehaviourUpdate
		{
			// Token: 0x060028BC RID: 10428 RVA: 0x00081767 File Offset: 0x0007F967
			// Note: this type is marked as 'beforefieldinit'.
			static ScriptRunBehaviourUpdate()
			{
				Il2CppClassPointerStore<Update.ScriptRunBehaviourUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Update>.NativeClassPtr, "ScriptRunBehaviourUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Update.ScriptRunBehaviourUpdate>.NativeClassPtr);
			}

			// Token: 0x060028BD RID: 10429 RVA: 0x00081787 File Offset: 0x0007F987
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Update.ScriptRunBehaviourUpdate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x020007AA RID: 1962
		[StructLayout(2)]
		public struct DirectorUpdate
		{
			// Token: 0x060028BE RID: 10430 RVA: 0x00081799 File Offset: 0x0007F999
			// Note: this type is marked as 'beforefieldinit'.
			static DirectorUpdate()
			{
				Il2CppClassPointerStore<Update.DirectorUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Update>.NativeClassPtr, "DirectorUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Update.DirectorUpdate>.NativeClassPtr);
			}

			// Token: 0x060028BF RID: 10431 RVA: 0x000817B9 File Offset: 0x0007F9B9
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Update.DirectorUpdate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x020007AB RID: 1963
		[StructLayout(2)]
		public struct ScriptRunDelayedDynamicFrameRate
		{
			// Token: 0x060028C0 RID: 10432 RVA: 0x000817CB File Offset: 0x0007F9CB
			// Note: this type is marked as 'beforefieldinit'.
			static ScriptRunDelayedDynamicFrameRate()
			{
				Il2CppClassPointerStore<Update.ScriptRunDelayedDynamicFrameRate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Update>.NativeClassPtr, "ScriptRunDelayedDynamicFrameRate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Update.ScriptRunDelayedDynamicFrameRate>.NativeClassPtr);
			}

			// Token: 0x060028C1 RID: 10433 RVA: 0x000817EB File Offset: 0x0007F9EB
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Update.ScriptRunDelayedDynamicFrameRate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x020007AC RID: 1964
		[StructLayout(2)]
		public struct ScriptRunDelayedTasks
		{
			// Token: 0x060028C2 RID: 10434 RVA: 0x000817FD File Offset: 0x0007F9FD
			// Note: this type is marked as 'beforefieldinit'.
			static ScriptRunDelayedTasks()
			{
				Il2CppClassPointerStore<Update.ScriptRunDelayedTasks>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Update>.NativeClassPtr, "ScriptRunDelayedTasks");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Update.ScriptRunDelayedTasks>.NativeClassPtr);
			}

			// Token: 0x060028C3 RID: 10435 RVA: 0x0008181D File Offset: 0x0007FA1D
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Update.ScriptRunDelayedTasks>.NativeClassPtr, ref this));
			}
		}
	}
}
