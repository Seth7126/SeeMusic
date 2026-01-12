using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200025D RID: 605
	public class TextureRegistry : Object
	{
		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x00092F04 File Offset: 0x00091104
		public unsafe static TextureRegistry instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654555, XrefRangeEnd = 654559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureRegistry.NativeMethodInfoPtr_get_instance_Public_Static_get_TextureRegistry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextureRegistry>(intPtr3) : null;
			}
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x00092F4C File Offset: 0x0009114C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 654574, RefRangeEnd = 654575, XrefRangeStart = 654559, XrefRangeEnd = 654574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture GetTexture(TextureId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureRegistry.NativeMethodInfoPtr_GetTexture_Public_Texture_TextureId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x00092FB4 File Offset: 0x000911B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654575, XrefRangeEnd = 654576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureId AllocAndAcquireDynamic()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureRegistry.NativeMethodInfoPtr_AllocAndAcquireDynamic_Public_TextureId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x00093004 File Offset: 0x00091204
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 654619, RefRangeEnd = 654622, XrefRangeStart = 654576, XrefRangeEnd = 654619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDynamic(TextureId id, Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureRegistry.NativeMethodInfoPtr_UpdateDynamic_Public_Void_TextureId_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x00093070 File Offset: 0x00091270
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 654660, RefRangeEnd = 654663, XrefRangeStart = 654622, XrefRangeEnd = 654660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureId AllocAndAcquire(Texture texture, bool dynamic)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dynamic;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureRegistry.NativeMethodInfoPtr_AllocAndAcquire_Private_TextureId_Texture_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F5D RID: 8029 RVA: 0x000930EC File Offset: 0x000912EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 654671, RefRangeEnd = 654674, XrefRangeStart = 654663, XrefRangeEnd = 654671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureId Acquire(Texture tex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureRegistry.NativeMethodInfoPtr_Acquire_Public_TextureId_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x00093154 File Offset: 0x00091354
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 654716, RefRangeEnd = 654719, XrefRangeStart = 654674, XrefRangeEnd = 654716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release(TextureId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureRegistry.NativeMethodInfoPtr_Release_Public_Void_TextureId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x000931A8 File Offset: 0x000913A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654719, XrefRangeEnd = 654742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureRegistry()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureRegistry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x000931F4 File Offset: 0x000913F4
		// Note: this type is marked as 'beforefieldinit'.
		static TextureRegistry()
		{
			Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextureRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr);
			TextureRegistry.NativeFieldInfoPtr_m_Textures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, "m_Textures");
			TextureRegistry.NativeFieldInfoPtr_m_TextureToId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, "m_TextureToId");
			TextureRegistry.NativeFieldInfoPtr_m_FreeIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, "m_FreeIds");
			TextureRegistry.NativeFieldInfoPtr_maxTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, "maxTextures");
			TextureRegistry.NativeFieldInfoPtr_field_Private_Static_TextureRegistry_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, "<instance>k__BackingField");
			TextureRegistry.NativeMethodInfoPtr_get_instance_Public_Static_get_TextureRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, 100666897);
			TextureRegistry.NativeMethodInfoPtr_GetTexture_Public_Texture_TextureId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, 100666898);
			TextureRegistry.NativeMethodInfoPtr_AllocAndAcquireDynamic_Public_TextureId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, 100666899);
			TextureRegistry.NativeMethodInfoPtr_UpdateDynamic_Public_Void_TextureId_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, 100666900);
			TextureRegistry.NativeMethodInfoPtr_AllocAndAcquire_Private_TextureId_Texture_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, 100666901);
			TextureRegistry.NativeMethodInfoPtr_Acquire_Public_TextureId_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, 100666902);
			TextureRegistry.NativeMethodInfoPtr_Release_Public_Void_TextureId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, 100666903);
			TextureRegistry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, 100666904);
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x000022B4 File Offset: 0x000004B4
		public TextureRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06001F62 RID: 8034 RVA: 0x00093328 File Offset: 0x00091528
		// (set) Token: 0x06001F63 RID: 8035 RVA: 0x0009335C File Offset: 0x0009155C
		public unsafe List<TextureRegistry.TextureInfo> m_Textures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.NativeFieldInfoPtr_m_Textures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TextureRegistry.TextureInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.NativeFieldInfoPtr_m_Textures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x00093384 File Offset: 0x00091584
		// (set) Token: 0x06001F65 RID: 8037 RVA: 0x000933B8 File Offset: 0x000915B8
		public unsafe Dictionary<Texture, TextureId> m_TextureToId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.NativeFieldInfoPtr_m_TextureToId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Texture, TextureId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.NativeFieldInfoPtr_m_TextureToId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06001F66 RID: 8038 RVA: 0x000933E0 File Offset: 0x000915E0
		// (set) Token: 0x06001F67 RID: 8039 RVA: 0x00093414 File Offset: 0x00091614
		public unsafe Stack<TextureId> m_FreeIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.NativeFieldInfoPtr_m_FreeIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<TextureId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.NativeFieldInfoPtr_m_FreeIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x0009343C File Offset: 0x0009163C
		// (set) Token: 0x06001F69 RID: 8041 RVA: 0x0009345A File Offset: 0x0009165A
		public unsafe static int maxTextures
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextureRegistry.NativeFieldInfoPtr_maxTextures, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureRegistry.NativeFieldInfoPtr_maxTextures, (void*)(&value));
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06001F6A RID: 8042 RVA: 0x0009346C File Offset: 0x0009166C
		// (set) Token: 0x06001F6B RID: 8043 RVA: 0x00093497 File Offset: 0x00091697
		public unsafe static TextureRegistry field_Private_Static_TextureRegistry_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureRegistry.NativeFieldInfoPtr_field_Private_Static_TextureRegistry_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureRegistry>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureRegistry.NativeFieldInfoPtr_field_Private_Static_TextureRegistry_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06001F6C RID: 8044 RVA: 0x00003789 File Offset: 0x00001989
		public void Acquire(TextureId id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001F6D RID: 8045 RVA: 0x00003789 File Offset: 0x00001989
		public TextureId TextureToId(Texture texture)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001F6E RID: 8046 RVA: 0x00003789 File Offset: 0x00001989
		public TextureRegistry.Statistics GatherStatistics()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400157D RID: 5501
		private static readonly IntPtr NativeFieldInfoPtr_m_Textures;

		// Token: 0x0400157E RID: 5502
		private static readonly IntPtr NativeFieldInfoPtr_m_TextureToId;

		// Token: 0x0400157F RID: 5503
		private static readonly IntPtr NativeFieldInfoPtr_m_FreeIds;

		// Token: 0x04001580 RID: 5504
		private static readonly IntPtr NativeFieldInfoPtr_maxTextures;

		// Token: 0x04001581 RID: 5505
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_TextureRegistry_0;

		// Token: 0x04001582 RID: 5506
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_TextureRegistry_0;

		// Token: 0x04001583 RID: 5507
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Public_Texture_TextureId_0;

		// Token: 0x04001584 RID: 5508
		private static readonly IntPtr NativeMethodInfoPtr_AllocAndAcquireDynamic_Public_TextureId_0;

		// Token: 0x04001585 RID: 5509
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDynamic_Public_Void_TextureId_Texture_0;

		// Token: 0x04001586 RID: 5510
		private static readonly IntPtr NativeMethodInfoPtr_AllocAndAcquire_Private_TextureId_Texture_Boolean_0;

		// Token: 0x04001587 RID: 5511
		private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_TextureId_Texture_0;

		// Token: 0x04001588 RID: 5512
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_TextureId_0;

		// Token: 0x04001589 RID: 5513
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200025E RID: 606
		public sealed class TextureInfo : ValueType
		{
			// Token: 0x06001F6F RID: 8047 RVA: 0x000934AC File Offset: 0x000916AC
			// Note: this type is marked as 'beforefieldinit'.
			static TextureInfo()
			{
				Il2CppClassPointerStore<TextureRegistry.TextureInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextureRegistry>.NativeClassPtr, "TextureInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureRegistry.TextureInfo>.NativeClassPtr);
				TextureRegistry.TextureInfo.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureRegistry.TextureInfo>.NativeClassPtr, "texture");
				TextureRegistry.TextureInfo.NativeFieldInfoPtr_dynamic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureRegistry.TextureInfo>.NativeClassPtr, "dynamic");
				TextureRegistry.TextureInfo.NativeFieldInfoPtr_refCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureRegistry.TextureInfo>.NativeClassPtr, "refCount");
			}

			// Token: 0x06001F70 RID: 8048 RVA: 0x0000679C File Offset: 0x0000499C
			public TextureInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001F71 RID: 8049 RVA: 0x00093513 File Offset: 0x00091713
			public TextureInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureRegistry.TextureInfo>.NativeClassPtr))
			{
			}

			// Token: 0x17000993 RID: 2451
			// (get) Token: 0x06001F72 RID: 8050 RVA: 0x00093528 File Offset: 0x00091728
			// (set) Token: 0x06001F73 RID: 8051 RVA: 0x0009355C File Offset: 0x0009175C
			public unsafe Texture texture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.TextureInfo.NativeFieldInfoPtr_texture);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.TextureInfo.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000994 RID: 2452
			// (get) Token: 0x06001F74 RID: 8052 RVA: 0x00093584 File Offset: 0x00091784
			// (set) Token: 0x06001F75 RID: 8053 RVA: 0x000935AC File Offset: 0x000917AC
			public unsafe bool dynamic
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.TextureInfo.NativeFieldInfoPtr_dynamic);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.TextureInfo.NativeFieldInfoPtr_dynamic)) = value;
				}
			}

			// Token: 0x17000995 RID: 2453
			// (get) Token: 0x06001F76 RID: 8054 RVA: 0x000935D0 File Offset: 0x000917D0
			// (set) Token: 0x06001F77 RID: 8055 RVA: 0x000935F8 File Offset: 0x000917F8
			public unsafe int refCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.TextureInfo.NativeFieldInfoPtr_refCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureRegistry.TextureInfo.NativeFieldInfoPtr_refCount)) = value;
				}
			}

			// Token: 0x0400158A RID: 5514
			private static readonly IntPtr NativeFieldInfoPtr_texture;

			// Token: 0x0400158B RID: 5515
			private static readonly IntPtr NativeFieldInfoPtr_dynamic;

			// Token: 0x0400158C RID: 5516
			private static readonly IntPtr NativeFieldInfoPtr_refCount;
		}

		// Token: 0x0200025F RID: 607
		public struct Statistics
		{
		}
	}
}
