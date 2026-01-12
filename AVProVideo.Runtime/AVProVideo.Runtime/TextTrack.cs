using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200007E RID: 126
	public class TextTrack : TrackBase
	{
		// Token: 0x060008D4 RID: 2260 RVA: 0x0002ED8C File Offset: 0x0002CF8C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextTrack()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextTrack>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextTrack.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0002EDD8 File Offset: 0x0002CFD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060608, XrefRangeEnd = 1060609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextTrack(int uid, string name, string language, bool isDefault)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextTrack>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(language);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDefault;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextTrack.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0002EE78 File Offset: 0x0002D078
		// Note: this type is marked as 'beforefieldinit'.
		static TextTrack()
		{
			Il2CppClassPointerStore<TextTrack>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "TextTrack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextTrack>.NativeClassPtr);
			TextTrack.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextTrack>.NativeClassPtr, 100664508);
			TextTrack.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextTrack>.NativeClassPtr, 100664509);
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0002E998 File Offset: 0x0002CB98
		public TextTrack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400081F RID: 2079
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000820 RID: 2080
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_Boolean_0;
	}
}
