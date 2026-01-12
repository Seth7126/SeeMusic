using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000162 RID: 354
	public sealed class Position : ValueType
	{
		// Token: 0x06001BEB RID: 7147 RVA: 0x0009A4DC File Offset: 0x000986DC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 496178, RefRangeEnd = 496191, XrefRangeStart = 496178, XrefRangeEnd = 496191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Position(int symbol, Object particle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Position>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref symbol;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Position.NativeMethodInfoPtr__ctor_Public_Void_Int32_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x0009A558 File Offset: 0x00098758
		// Note: this type is marked as 'beforefieldinit'.
		static Position()
		{
			Il2CppClassPointerStore<Position>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Position");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Position>.NativeClassPtr);
			Position.NativeFieldInfoPtr_symbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Position>.NativeClassPtr, "symbol");
			Position.NativeFieldInfoPtr_particle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Position>.NativeClassPtr, "particle");
			Position.NativeMethodInfoPtr__ctor_Public_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Position>.NativeClassPtr, 100667175);
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x0000A113 File Offset: 0x00008313
		public Position(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x0009A5C4 File Offset: 0x000987C4
		public Position()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Position>.NativeClassPtr))
		{
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06001BEF RID: 7151 RVA: 0x0009A5D8 File Offset: 0x000987D8
		// (set) Token: 0x06001BF0 RID: 7152 RVA: 0x0009A600 File Offset: 0x00098800
		public unsafe int symbol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Position.NativeFieldInfoPtr_symbol);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Position.NativeFieldInfoPtr_symbol)) = value;
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06001BF1 RID: 7153 RVA: 0x0009A624 File Offset: 0x00098824
		// (set) Token: 0x06001BF2 RID: 7154 RVA: 0x0009A658 File Offset: 0x00098858
		public unsafe Object particle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Position.NativeFieldInfoPtr_particle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Position.NativeFieldInfoPtr_particle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400167A RID: 5754
		private static readonly IntPtr NativeFieldInfoPtr_symbol;

		// Token: 0x0400167B RID: 5755
		private static readonly IntPtr NativeFieldInfoPtr_particle;

		// Token: 0x0400167C RID: 5756
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Object_0;
	}
}
