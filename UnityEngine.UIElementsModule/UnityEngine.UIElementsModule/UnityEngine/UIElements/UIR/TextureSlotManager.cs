using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000322 RID: 802
	public class TextureSlotManager : Object
	{
		// Token: 0x06002A76 RID: 10870 RVA: 0x000C7828 File Offset: 0x000C5A28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667873, XrefRangeEnd = 667902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureSlotManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureSlotManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x000C7874 File Offset: 0x000C5A74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 667911, RefRangeEnd = 667914, XrefRangeStart = 667902, XrefRangeEnd = 667911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureSlotManager.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x000C78B8 File Offset: 0x000C5AB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667914, XrefRangeEnd = 667918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartNewBatch()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureSlotManager.NativeMethodInfoPtr_StartNewBatch_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x000C78FC File Offset: 0x000C5AFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667928, RefRangeEnd = 667929, XrefRangeStart = 667918, XrefRangeEnd = 667928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(TextureId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureSlotManager.NativeMethodInfoPtr_IndexOf_Public_Int32_TextureId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x000C7960 File Offset: 0x000C5B60
		[CallerCount(0)]
		public unsafe void MarkUsed(int slotIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref slotIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureSlotManager.NativeMethodInfoPtr_MarkUsed_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06002A7B RID: 10875 RVA: 0x000C79B4 File Offset: 0x000C5BB4
		// (set) Token: 0x06002A7C RID: 10876 RVA: 0x000C7A04 File Offset: 0x000C5C04
		public unsafe int FreeSlots
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureSlotManager.NativeMethodInfoPtr_get_FreeSlots_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureSlotManager.NativeMethodInfoPtr_set_FreeSlots_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x000C7A58 File Offset: 0x000C5C58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667934, RefRangeEnd = 667935, XrefRangeStart = 667929, XrefRangeEnd = 667934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindOldestSlot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureSlotManager.NativeMethodInfoPtr_FindOldestSlot_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x000C7AA8 File Offset: 0x000C5CA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667952, RefRangeEnd = 667953, XrefRangeStart = 667935, XrefRangeEnd = 667952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Bind(TextureId id, int slot, MaterialPropertyBlock mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref slot;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureSlotManager.NativeMethodInfoPtr_Bind_Public_Void_TextureId_Int32_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A7F RID: 10879 RVA: 0x000C7B28 File Offset: 0x000C5D28
		// Note: this type is marked as 'beforefieldinit'.
		static TextureSlotManager()
		{
			Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "TextureSlotManager");
			TextureSlotManager.NativeFieldInfoPtr_k_SlotCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, "k_SlotCount");
			TextureSlotManager.NativeFieldInfoPtr_slotIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, "slotIds");
			TextureSlotManager.NativeFieldInfoPtr_textureTableId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, "textureTableId");
			TextureSlotManager.NativeFieldInfoPtr_m_Textures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, "m_Textures");
			TextureSlotManager.NativeFieldInfoPtr_m_Tickets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, "m_Tickets");
			TextureSlotManager.NativeFieldInfoPtr_m_CurrentTicket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, "m_CurrentTicket");
			TextureSlotManager.NativeFieldInfoPtr_m_FirstUsedTicket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, "m_FirstUsedTicket");
			TextureSlotManager.NativeFieldInfoPtr_m_GpuTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, "m_GpuTextures");
			TextureSlotManager.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, "<FreeSlots>k__BackingField");
			TextureSlotManager.NativeFieldInfoPtr_textureRegistry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, "textureRegistry");
			TextureSlotManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, 100668143);
			TextureSlotManager.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, 100668144);
			TextureSlotManager.NativeMethodInfoPtr_StartNewBatch_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, 100668145);
			TextureSlotManager.NativeMethodInfoPtr_IndexOf_Public_Int32_TextureId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, 100668146);
			TextureSlotManager.NativeMethodInfoPtr_MarkUsed_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, 100668147);
			TextureSlotManager.NativeMethodInfoPtr_get_FreeSlots_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, 100668148);
			TextureSlotManager.NativeMethodInfoPtr_set_FreeSlots_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, 100668149);
			TextureSlotManager.NativeMethodInfoPtr_FindOldestSlot_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, 100668150);
			TextureSlotManager.NativeMethodInfoPtr_Bind_Public_Void_TextureId_Int32_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureSlotManager>.NativeClassPtr, 100668151);
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x000022B4 File Offset: 0x000004B4
		public TextureSlotManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06002A81 RID: 10881 RVA: 0x000C7CCC File Offset: 0x000C5ECC
		// (set) Token: 0x06002A82 RID: 10882 RVA: 0x000C7CEA File Offset: 0x000C5EEA
		public unsafe static int k_SlotCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextureSlotManager.NativeFieldInfoPtr_k_SlotCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureSlotManager.NativeFieldInfoPtr_k_SlotCount, (void*)(&value));
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06002A83 RID: 10883 RVA: 0x000C7CFC File Offset: 0x000C5EFC
		// (set) Token: 0x06002A84 RID: 10884 RVA: 0x000C7D27 File Offset: 0x000C5F27
		public unsafe static Il2CppStructArray<int> slotIds
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureSlotManager.NativeFieldInfoPtr_slotIds, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureSlotManager.NativeFieldInfoPtr_slotIds, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06002A85 RID: 10885 RVA: 0x000C7D3C File Offset: 0x000C5F3C
		// (set) Token: 0x06002A86 RID: 10886 RVA: 0x000C7D5A File Offset: 0x000C5F5A
		public unsafe static int textureTableId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextureSlotManager.NativeFieldInfoPtr_textureTableId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureSlotManager.NativeFieldInfoPtr_textureTableId, (void*)(&value));
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06002A87 RID: 10887 RVA: 0x000C7D6C File Offset: 0x000C5F6C
		// (set) Token: 0x06002A88 RID: 10888 RVA: 0x000C7DA0 File Offset: 0x000C5FA0
		public unsafe Il2CppStructArray<TextureId> m_Textures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_m_Textures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<TextureId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_m_Textures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06002A89 RID: 10889 RVA: 0x000C7DC8 File Offset: 0x000C5FC8
		// (set) Token: 0x06002A8A RID: 10890 RVA: 0x000C7DFC File Offset: 0x000C5FFC
		public unsafe Il2CppStructArray<int> m_Tickets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_m_Tickets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_m_Tickets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06002A8B RID: 10891 RVA: 0x000C7E24 File Offset: 0x000C6024
		// (set) Token: 0x06002A8C RID: 10892 RVA: 0x000C7E4C File Offset: 0x000C604C
		public unsafe int m_CurrentTicket
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_m_CurrentTicket);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_m_CurrentTicket)) = value;
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06002A8D RID: 10893 RVA: 0x000C7E70 File Offset: 0x000C6070
		// (set) Token: 0x06002A8E RID: 10894 RVA: 0x000C7E98 File Offset: 0x000C6098
		public unsafe int m_FirstUsedTicket
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_m_FirstUsedTicket);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_m_FirstUsedTicket)) = value;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06002A8F RID: 10895 RVA: 0x000C7EBC File Offset: 0x000C60BC
		// (set) Token: 0x06002A90 RID: 10896 RVA: 0x000C7EF0 File Offset: 0x000C60F0
		public unsafe Il2CppStructArray<Vector4> m_GpuTextures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_m_GpuTextures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_m_GpuTextures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000C7F18 File Offset: 0x000C6118
		// (set) Token: 0x06002A92 RID: 10898 RVA: 0x000C7F40 File Offset: 0x000C6140
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06002A93 RID: 10899 RVA: 0x000C7F64 File Offset: 0x000C6164
		// (set) Token: 0x06002A94 RID: 10900 RVA: 0x000C7F98 File Offset: 0x000C6198
		public unsafe TextureRegistry textureRegistry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_textureRegistry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureSlotManager.NativeFieldInfoPtr_textureRegistry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001DAE RID: 7598
		private static readonly IntPtr NativeFieldInfoPtr_k_SlotCount;

		// Token: 0x04001DAF RID: 7599
		private static readonly IntPtr NativeFieldInfoPtr_slotIds;

		// Token: 0x04001DB0 RID: 7600
		private static readonly IntPtr NativeFieldInfoPtr_textureTableId;

		// Token: 0x04001DB1 RID: 7601
		private static readonly IntPtr NativeFieldInfoPtr_m_Textures;

		// Token: 0x04001DB2 RID: 7602
		private static readonly IntPtr NativeFieldInfoPtr_m_Tickets;

		// Token: 0x04001DB3 RID: 7603
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentTicket;

		// Token: 0x04001DB4 RID: 7604
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstUsedTicket;

		// Token: 0x04001DB5 RID: 7605
		private static readonly IntPtr NativeFieldInfoPtr_m_GpuTextures;

		// Token: 0x04001DB6 RID: 7606
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04001DB7 RID: 7607
		private static readonly IntPtr NativeFieldInfoPtr_textureRegistry;

		// Token: 0x04001DB8 RID: 7608
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001DB9 RID: 7609
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04001DBA RID: 7610
		private static readonly IntPtr NativeMethodInfoPtr_StartNewBatch_Public_Void_0;

		// Token: 0x04001DBB RID: 7611
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_TextureId_0;

		// Token: 0x04001DBC RID: 7612
		private static readonly IntPtr NativeMethodInfoPtr_MarkUsed_Public_Void_Int32_0;

		// Token: 0x04001DBD RID: 7613
		private static readonly IntPtr NativeMethodInfoPtr_get_FreeSlots_Public_get_Int32_0;

		// Token: 0x04001DBE RID: 7614
		private static readonly IntPtr NativeMethodInfoPtr_set_FreeSlots_Private_set_Void_Int32_0;

		// Token: 0x04001DBF RID: 7615
		private static readonly IntPtr NativeMethodInfoPtr_FindOldestSlot_Public_Int32_0;

		// Token: 0x04001DC0 RID: 7616
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Void_TextureId_Int32_MaterialPropertyBlock_0;
	}
}
