using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x0200000C RID: 12
	public class RiffTypeChunk : Chunk
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000033F4 File Offset: 0x000015F4
		public unsafe string TypeId
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RiffTypeChunk.NativeMethodInfoPtr_get_TypeId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003440 File Offset: 0x00001640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123999, XrefRangeEnd = 1124009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RiffTypeChunk(string id, int size, BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RiffTypeChunk>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RiffTypeChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000034D0 File Offset: 0x000016D0
		// Note: this type is marked as 'beforefieldinit'.
		static RiffTypeChunk()
		{
			Il2CppClassPointerStore<RiffTypeChunk>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Util.Riff", "RiffTypeChunk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RiffTypeChunk>.NativeClassPtr);
			RiffTypeChunk.NativeFieldInfoPtr_typeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RiffTypeChunk>.NativeClassPtr, "typeId");
			RiffTypeChunk.NativeMethodInfoPtr_get_TypeId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RiffTypeChunk>.NativeClassPtr, 100663328);
			RiffTypeChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RiffTypeChunk>.NativeClassPtr, 100663329);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000353C File Offset: 0x0000173C
		public RiffTypeChunk(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003548 File Offset: 0x00001748
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00003571 File Offset: 0x00001771
		public unsafe string typeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RiffTypeChunk.NativeFieldInfoPtr_typeId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RiffTypeChunk.NativeFieldInfoPtr_typeId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeFieldInfoPtr_typeId;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeId_Public_get_String_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0;
	}
}
