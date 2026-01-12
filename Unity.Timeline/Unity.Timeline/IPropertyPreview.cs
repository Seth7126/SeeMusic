using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x02000047 RID: 71
	public class IPropertyPreview : Il2CppObjectBase
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x000157A0 File Offset: 0x000139A0
		[CallerCount(0)]
		public unsafe virtual void GatherProperties(PlayableDirector director, IPropertyCollector driver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(driver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPropertyPreview.NativeMethodInfoPtr_GatherProperties_Public_Abstract_Virtual_New_Void_PlayableDirector_IPropertyCollector_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001581C File Offset: 0x00013A1C
		// Note: this type is marked as 'beforefieldinit'.
		static IPropertyPreview()
		{
			Il2CppClassPointerStore<IPropertyPreview>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "IPropertyPreview");
			IPropertyPreview.NativeMethodInfoPtr_GatherProperties_Public_Abstract_Virtual_New_Void_PlayableDirector_IPropertyCollector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPropertyPreview>.NativeClassPtr, 100663832);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x000072E6 File Offset: 0x000054E6
		public IPropertyPreview(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_GatherProperties_Public_Abstract_Virtual_New_Void_PlayableDirector_IPropertyCollector_0;
	}
}
