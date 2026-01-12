using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000022 RID: 34
	public class Generator : Object
	{
		// Token: 0x0600013F RID: 319 RVA: 0x00007240 File Offset: 0x00005440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124625, XrefRangeEnd = 1124626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Generator(BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Generator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000140 RID: 320 RVA: 0x000072A4 File Offset: 0x000054A4
		public unsafe GeneratorEnum GeneratorType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_GeneratorType_Public_get_GeneratorEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000141 RID: 321 RVA: 0x000072F4 File Offset: 0x000054F4
		public unsafe short AmountInt16
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_AmountInt16_Public_get_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00007344 File Offset: 0x00005544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124626, XrefRangeEnd = 1124635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Generator.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000739C File Offset: 0x0000559C
		// Note: this type is marked as 'beforefieldinit'.
		static Generator()
		{
			Il2CppClassPointerStore<Generator>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "Generator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Generator>.NativeClassPtr);
			Generator.NativeFieldInfoPtr_gentype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "gentype");
			Generator.NativeFieldInfoPtr_rawAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "rawAmount");
			Generator.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663399);
			Generator.NativeMethodInfoPtr_get_GeneratorType_Public_get_GeneratorEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663400);
			Generator.NativeMethodInfoPtr_get_AmountInt16_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663401);
			Generator.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663402);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000245C File Offset: 0x0000065C
		public Generator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00007444 File Offset: 0x00005644
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000746C File Offset: 0x0000566C
		public unsafe GeneratorEnum gentype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_gentype);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_gentype)) = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00007490 File Offset: 0x00005690
		// (set) Token: 0x06000148 RID: 328 RVA: 0x000074B8 File Offset: 0x000056B8
		public unsafe ushort rawAmount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_rawAmount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_rawAmount)) = value;
			}
		}

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeFieldInfoPtr_gentype;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeFieldInfoPtr_rawAmount;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_get_GeneratorType_Public_get_GeneratorEnum_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_get_AmountInt16_Public_get_Int16_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
