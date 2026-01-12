using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000163 RID: 355
	public class Positions : Object
	{
		// Token: 0x06001BF3 RID: 7155 RVA: 0x0009A680 File Offset: 0x00098880
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 523816, RefRangeEnd = 523820, XrefRangeStart = 523812, XrefRangeEnd = 523816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Add(int symbol, Object particle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref symbol;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Positions.NativeMethodInfoPtr_Add_Public_Int32_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700090D RID: 2317
		public unsafe Position this[int pos]
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 523823, RefRangeEnd = 523841, XrefRangeStart = 523820, XrefRangeEnd = 523823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref pos;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Positions.NativeMethodInfoPtr_get_Item_Public_get_Position_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new Position(intPtr);
				}
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06001BF5 RID: 7157 RVA: 0x0009A75C File Offset: 0x0009895C
		public unsafe int Count
		{
			[CallerCount(229)]
			[CachedScanResults(RefRangeStart = 521782, RefRangeEnd = 522011, XrefRangeStart = 521782, XrefRangeEnd = 522011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Positions.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x0009A7AC File Offset: 0x000989AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523841, XrefRangeEnd = 523848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Positions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Positions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Positions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x0009A7F8 File Offset: 0x000989F8
		// Note: this type is marked as 'beforefieldinit'.
		static Positions()
		{
			Il2CppClassPointerStore<Positions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Positions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Positions>.NativeClassPtr);
			Positions.NativeFieldInfoPtr_positions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Positions>.NativeClassPtr, "positions");
			Positions.NativeMethodInfoPtr_Add_Public_Int32_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Positions>.NativeClassPtr, 100667176);
			Positions.NativeMethodInfoPtr_get_Item_Public_get_Position_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Positions>.NativeClassPtr, 100667177);
			Positions.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Positions>.NativeClassPtr, 100667178);
			Positions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Positions>.NativeClassPtr, 100667179);
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x000021EC File Offset: 0x000003EC
		public Positions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06001BF9 RID: 7161 RVA: 0x0009A88C File Offset: 0x00098A8C
		// (set) Token: 0x06001BFA RID: 7162 RVA: 0x0009A8C0 File Offset: 0x00098AC0
		public unsafe ArrayList positions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Positions.NativeFieldInfoPtr_positions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Positions.NativeFieldInfoPtr_positions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400167D RID: 5757
		private static readonly IntPtr NativeFieldInfoPtr_positions;

		// Token: 0x0400167E RID: 5758
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Int32_Int32_Object_0;

		// Token: 0x0400167F RID: 5759
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Position_Int32_0;

		// Token: 0x04001680 RID: 5760
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04001681 RID: 5761
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
