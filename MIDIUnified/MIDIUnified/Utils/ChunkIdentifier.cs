using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.Utils
{
	// Token: 0x020000C7 RID: 199
	public class ChunkIdentifier : Object
	{
		// Token: 0x06000F78 RID: 3960 RVA: 0x00045FC0 File Offset: 0x000441C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953472, XrefRangeEnd = 953492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ChunkIdentifierToInt32(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChunkIdentifier.NativeMethodInfoPtr_ChunkIdentifierToInt32_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00046018 File Offset: 0x00044218
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChunkIdentifier()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChunkIdentifier>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChunkIdentifier.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00046064 File Offset: 0x00044264
		// Note: this type is marked as 'beforefieldinit'.
		static ChunkIdentifier()
		{
			Il2CppClassPointerStore<ChunkIdentifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Utils", "ChunkIdentifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChunkIdentifier>.NativeClassPtr);
			ChunkIdentifier.NativeMethodInfoPtr_ChunkIdentifierToInt32_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChunkIdentifier>.NativeClassPtr, 100664893);
			ChunkIdentifier.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChunkIdentifier>.NativeClassPtr, 100664894);
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x000024BB File Offset: 0x000006BB
		public ChunkIdentifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C31 RID: 3121
		private static readonly IntPtr NativeMethodInfoPtr_ChunkIdentifierToInt32_Public_Static_Int32_String_0;

		// Token: 0x04000C32 RID: 3122
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
