using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000570 RID: 1392
	public sealed class FixedBufferAttribute : Attribute
	{
		// Token: 0x06004325 RID: 17189 RVA: 0x0016B32C File Offset: 0x0016952C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 778604, RefRangeEnd = 778609, XrefRangeStart = 778604, XrefRangeEnd = 778609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FixedBufferAttribute(Type elementType, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FixedBufferAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedBufferAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06004326 RID: 17190 RVA: 0x0016B3A4 File Offset: 0x001695A4
		public unsafe Type ElementType
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedBufferAttribute.NativeMethodInfoPtr_get_ElementType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06004327 RID: 17191 RVA: 0x0016B3FC File Offset: 0x001695FC
		public unsafe int Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedBufferAttribute.NativeMethodInfoPtr_get_Length_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004328 RID: 17192 RVA: 0x0016B44C File Offset: 0x0016964C
		// Note: this type is marked as 'beforefieldinit'.
		static FixedBufferAttribute()
		{
			Il2CppClassPointerStore<FixedBufferAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "FixedBufferAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FixedBufferAttribute>.NativeClassPtr);
			FixedBufferAttribute.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedBufferAttribute>.NativeClassPtr, "<ElementType>k__BackingField");
			FixedBufferAttribute.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedBufferAttribute>.NativeClassPtr, "<Length>k__BackingField");
			FixedBufferAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedBufferAttribute>.NativeClassPtr, 100672221);
			FixedBufferAttribute.NativeMethodInfoPtr_get_ElementType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedBufferAttribute>.NativeClassPtr, 100672222);
			FixedBufferAttribute.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedBufferAttribute>.NativeClassPtr, 100672223);
		}

		// Token: 0x06004329 RID: 17193 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public FixedBufferAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x0600432A RID: 17194 RVA: 0x0016B4E0 File Offset: 0x001696E0
		// (set) Token: 0x0600432B RID: 17195 RVA: 0x0016B514 File Offset: 0x00169714
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedBufferAttribute.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedBufferAttribute.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x0600432C RID: 17196 RVA: 0x0016B53C File Offset: 0x0016973C
		// (set) Token: 0x0600432D RID: 17197 RVA: 0x0016B564 File Offset: 0x00169764
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedBufferAttribute.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedBufferAttribute.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x0400383D RID: 14397
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x0400383E RID: 14398
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400383F RID: 14399
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_Int32_0;

		// Token: 0x04003840 RID: 14400
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementType_Public_get_Type_0;

		// Token: 0x04003841 RID: 14401
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;
	}
}
