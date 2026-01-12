using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.Remoting.Lifetime
{
	// Token: 0x02000446 RID: 1094
	public class ISponsor : Il2CppObjectBase
	{
		// Token: 0x0600358C RID: 13708 RVA: 0x0012B9E0 File Offset: 0x00129BE0
		[CallerCount(0)]
		public unsafe virtual TimeSpan Renewal(ILease lease)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lease);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISponsor.NativeMethodInfoPtr_Renewal_Public_Abstract_Virtual_New_TimeSpan_ILease_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x0012BA52 File Offset: 0x00129C52
		// Note: this type is marked as 'beforefieldinit'.
		static ISponsor()
		{
			Il2CppClassPointerStore<ISponsor>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Lifetime", "ISponsor");
			ISponsor.NativeMethodInfoPtr_Renewal_Public_Abstract_Virtual_New_TimeSpan_ILease_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISponsor>.NativeClassPtr, 100670820);
		}

		// Token: 0x0600358E RID: 13710 RVA: 0x000068BA File Offset: 0x00004ABA
		public ISponsor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002E9F RID: 11935
		private static readonly IntPtr NativeMethodInfoPtr_Renewal_Public_Abstract_Virtual_New_TimeSpan_ILease_0;
	}
}
