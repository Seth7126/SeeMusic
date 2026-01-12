using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x020000FA RID: 250
	public class CoreRPHelpURLAttribute : HelpURLAttribute
	{
		// Token: 0x06000BD9 RID: 3033 RVA: 0x000385C0 File Offset: 0x000367C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 931262, RefRangeEnd = 931263, XrefRangeStart = 931256, XrefRangeEnd = 931262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreRPHelpURLAttribute(string pageName, string packageName = "com.unity.render-pipelines.core")
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreRPHelpURLAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pageName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(packageName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRPHelpURLAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0003863A File Offset: 0x0003683A
		// Note: this type is marked as 'beforefieldinit'.
		static CoreRPHelpURLAttribute()
		{
			Il2CppClassPointerStore<CoreRPHelpURLAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "CoreRPHelpURLAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreRPHelpURLAttribute>.NativeClassPtr);
			CoreRPHelpURLAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRPHelpURLAttribute>.NativeClassPtr, 100664511);
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00038673 File Offset: 0x00036873
		public CoreRPHelpURLAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;
	}
}
