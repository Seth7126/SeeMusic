using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Jobs
{
	// Token: 0x020006BC RID: 1724
	public class IJobParallelForTransform : Il2CppObjectBase
	{
		// Token: 0x06002400 RID: 9216 RVA: 0x00072C24 File Offset: 0x00070E24
		[CallerCount(0)]
		public unsafe virtual void Execute(int index, TransformAccess transform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transform;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJobParallelForTransform.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_Int32_TransformAccess_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x00072C96 File Offset: 0x00070E96
		// Note: this type is marked as 'beforefieldinit'.
		static IJobParallelForTransform()
		{
			Il2CppClassPointerStore<IJobParallelForTransform>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Jobs", "IJobParallelForTransform");
			IJobParallelForTransform.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_Int32_TransformAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJobParallelForTransform>.NativeClassPtr, 100665989);
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x000048D8 File Offset: 0x00002AD8
		public IJobParallelForTransform(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001618 RID: 5656
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_Int32_TransformAccess_0;
	}
}
