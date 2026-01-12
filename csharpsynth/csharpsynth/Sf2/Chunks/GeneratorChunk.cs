using System;
using AudioSynthesis.Util.Riff;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2.Chunks
{
	// Token: 0x0200002E RID: 46
	public class GeneratorChunk : Chunk
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000A380 File Offset: 0x00008580
		public unsafe Il2CppReferenceArray<Generator> Generators
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneratorChunk.NativeMethodInfoPtr_get_Generators_Public_get_Il2CppReferenceArray_1_Generator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Generator>>(intPtr3) : null;
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000A3D8 File Offset: 0x000085D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1125092, RefRangeEnd = 1125094, XrefRangeStart = 1125077, XrefRangeEnd = 1125092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GeneratorChunk(string id, int size, BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GeneratorChunk>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneratorChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000A468 File Offset: 0x00008668
		// Note: this type is marked as 'beforefieldinit'.
		static GeneratorChunk()
		{
			Il2CppClassPointerStore<GeneratorChunk>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2.Chunks", "GeneratorChunk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GeneratorChunk>.NativeClassPtr);
			GeneratorChunk.NativeFieldInfoPtr_generators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorChunk>.NativeClassPtr, "generators");
			GeneratorChunk.NativeMethodInfoPtr_get_Generators_Public_get_Il2CppReferenceArray_1_Generator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratorChunk>.NativeClassPtr, 100663460);
			GeneratorChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratorChunk>.NativeClassPtr, 100663461);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000353C File Offset: 0x0000173C
		public GeneratorChunk(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000A4D4 File Offset: 0x000086D4
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000A508 File Offset: 0x00008708
		public unsafe Il2CppReferenceArray<Generator> generators
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorChunk.NativeFieldInfoPtr_generators);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Generator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorChunk.NativeFieldInfoPtr_generators), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeFieldInfoPtr_generators;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_get_Generators_Public_get_Il2CppReferenceArray_1_Generator_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0;
	}
}
