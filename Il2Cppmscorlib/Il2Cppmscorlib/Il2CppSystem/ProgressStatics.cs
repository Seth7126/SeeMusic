using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;

namespace Il2CppSystem
{
	// Token: 0x0200013B RID: 315
	public static class ProgressStatics : Object
	{
		// Token: 0x06000FEE RID: 4078 RVA: 0x00060605 File Offset: 0x0005E805
		// Note: this type is marked as 'beforefieldinit'.
		static ProgressStatics()
		{
			Il2CppClassPointerStore<ProgressStatics>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ProgressStatics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProgressStatics>.NativeClassPtr);
			ProgressStatics.NativeFieldInfoPtr_DefaultContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProgressStatics>.NativeClassPtr, "DefaultContext");
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0000215C File Offset: 0x0000035C
		public ProgressStatics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x00060640 File Offset: 0x0005E840
		// (set) Token: 0x06000FF1 RID: 4081 RVA: 0x0006066B File Offset: 0x0005E86B
		public unsafe static SynchronizationContext DefaultContext
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ProgressStatics.NativeFieldInfoPtr_DefaultContext, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProgressStatics.NativeFieldInfoPtr_DefaultContext, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EA0 RID: 3744
		private static readonly IntPtr NativeFieldInfoPtr_DefaultContext;
	}
}
