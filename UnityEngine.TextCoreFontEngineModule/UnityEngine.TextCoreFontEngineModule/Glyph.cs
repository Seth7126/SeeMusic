using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.TextCore.LowLevel;

namespace UnityEngine.TextCore
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class Glyph : Object
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000044C4 File Offset: 0x000026C4
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00004514 File Offset: 0x00002714
		public unsafe uint index
		{
			[CallerCount(37)]
			[CachedScanResults(RefRangeStart = 659993, RefRangeEnd = 660030, XrefRangeStart = 659993, XrefRangeEnd = 660030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr_get_index_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr_set_index_Public_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00004568 File Offset: 0x00002768
		// (set) Token: 0x06000081 RID: 129 RVA: 0x000045B8 File Offset: 0x000027B8
		public unsafe GlyphMetrics metrics
		{
			[CallerCount(49)]
			[CachedScanResults(RefRangeStart = 1167752, RefRangeEnd = 1167801, XrefRangeStart = 1167752, XrefRangeEnd = 1167752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr_get_metrics_Public_get_GlyphMetrics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1167801, RefRangeEnd = 1167805, XrefRangeStart = 1167801, XrefRangeEnd = 1167801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr_set_metrics_Public_set_Void_GlyphMetrics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000460C File Offset: 0x0000280C
		// (set) Token: 0x06000083 RID: 131 RVA: 0x0000465C File Offset: 0x0000285C
		public unsafe GlyphRect glyphRect
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 1087184, RefRangeEnd = 1087206, XrefRangeStart = 1087184, XrefRangeEnd = 1087206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr_get_glyphRect_Public_get_GlyphRect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 722833, RefRangeEnd = 722838, XrefRangeStart = 722833, XrefRangeEnd = 722838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr_set_glyphRect_Public_set_Void_GlyphRect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000046B0 File Offset: 0x000028B0
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00004700 File Offset: 0x00002900
		public unsafe float scale
		{
			[CallerCount(33)]
			[CachedScanResults(RefRangeStart = 997608, RefRangeEnd = 997641, XrefRangeStart = 997608, XrefRangeEnd = 997641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr_get_scale_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 485537, RefRangeEnd = 485542, XrefRangeStart = 485537, XrefRangeEnd = 485542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004754 File Offset: 0x00002954
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000047A4 File Offset: 0x000029A4
		public unsafe int atlasIndex
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1167805, RefRangeEnd = 1167811, XrefRangeStart = 1167805, XrefRangeEnd = 1167805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr_get_atlasIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 173242, RefRangeEnd = 173254, XrefRangeStart = 173242, XrefRangeEnd = 173254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr_set_atlasIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000047F8 File Offset: 0x000029F8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1167812, RefRangeEnd = 1167818, XrefRangeStart = 1167811, XrefRangeEnd = 1167812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Glyph()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Glyph>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004844 File Offset: 0x00002A44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167818, XrefRangeEnd = 1167819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Glyph(GlyphMarshallingStruct glyphStruct)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Glyph>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref glyphStruct;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr__ctor_Internal_Void_GlyphMarshallingStruct_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000048A4 File Offset: 0x00002AA4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1167820, RefRangeEnd = 1167823, XrefRangeStart = 1167819, XrefRangeEnd = 1167820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Glyph(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Glyph>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref metrics;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref glyphRect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlasIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Glyph.NativeMethodInfoPtr__ctor_Public_Void_UInt32_GlyphMetrics_GlyphRect_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004950 File Offset: 0x00002B50
		// Note: this type is marked as 'beforefieldinit'.
		static Glyph()
		{
			Il2CppClassPointerStore<Glyph>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreFontEngineModule.dll", "UnityEngine.TextCore", "Glyph");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Glyph>.NativeClassPtr);
			Glyph.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Glyph>.NativeClassPtr, "m_Index");
			Glyph.NativeFieldInfoPtr_m_Metrics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Glyph>.NativeClassPtr, "m_Metrics");
			Glyph.NativeFieldInfoPtr_m_GlyphRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Glyph>.NativeClassPtr, "m_GlyphRect");
			Glyph.NativeFieldInfoPtr_m_Scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Glyph>.NativeClassPtr, "m_Scale");
			Glyph.NativeFieldInfoPtr_m_AtlasIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Glyph>.NativeClassPtr, "m_AtlasIndex");
			Glyph.NativeFieldInfoPtr_m_ClassDefinitionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Glyph>.NativeClassPtr, "m_ClassDefinitionType");
			Glyph.NativeMethodInfoPtr_get_index_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663354);
			Glyph.NativeMethodInfoPtr_set_index_Public_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663355);
			Glyph.NativeMethodInfoPtr_get_metrics_Public_get_GlyphMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663356);
			Glyph.NativeMethodInfoPtr_set_metrics_Public_set_Void_GlyphMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663357);
			Glyph.NativeMethodInfoPtr_get_glyphRect_Public_get_GlyphRect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663358);
			Glyph.NativeMethodInfoPtr_set_glyphRect_Public_set_Void_GlyphRect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663359);
			Glyph.NativeMethodInfoPtr_get_scale_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663360);
			Glyph.NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663361);
			Glyph.NativeMethodInfoPtr_get_atlasIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663362);
			Glyph.NativeMethodInfoPtr_set_atlasIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663363);
			Glyph.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663364);
			Glyph.NativeMethodInfoPtr__ctor_Internal_Void_GlyphMarshallingStruct_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663365);
			Glyph.NativeMethodInfoPtr__ctor_Public_Void_UInt32_GlyphMetrics_GlyphRect_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Glyph>.NativeClassPtr, 100663366);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004AFC File Offset: 0x00002CFC
		public Glyph(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00004B08 File Offset: 0x00002D08
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00004B30 File Offset: 0x00002D30
		public unsafe uint m_Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_Index)) = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00004B54 File Offset: 0x00002D54
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00004B7C File Offset: 0x00002D7C
		public unsafe GlyphMetrics m_Metrics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_Metrics);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_Metrics)) = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004BA0 File Offset: 0x00002DA0
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00004BC8 File Offset: 0x00002DC8
		public unsafe GlyphRect m_GlyphRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_GlyphRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_GlyphRect)) = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004BEC File Offset: 0x00002DEC
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00004C14 File Offset: 0x00002E14
		public unsafe float m_Scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_Scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_Scale)) = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00004C38 File Offset: 0x00002E38
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00004C60 File Offset: 0x00002E60
		public unsafe int m_AtlasIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_AtlasIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_AtlasIndex)) = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004C84 File Offset: 0x00002E84
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00004CAC File Offset: 0x00002EAC
		public unsafe GlyphClassDefinitionType m_ClassDefinitionType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_ClassDefinitionType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Glyph.NativeFieldInfoPtr_m_ClassDefinitionType)) = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00004CD0 File Offset: 0x00002ED0
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00004CE8 File Offset: 0x00002EE8
		public GlyphClassDefinitionType classDefinitionType
		{
			get
			{
				return this.m_ClassDefinitionType;
			}
			set
			{
				this.m_ClassDefinitionType = value;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004CF4 File Offset: 0x00002EF4
		public bool Compare(Glyph other)
		{
			return this.index == other.index && this.metrics == other.metrics && this.glyphRect == other.glyphRect && this.scale == other.scale && this.atlasIndex == other.atlasIndex;
		}

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr_m_Index;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr_m_Metrics;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphRect;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_m_Scale;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr_m_AtlasIndex;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr_m_ClassDefinitionType;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_get_index_Public_get_UInt32_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_set_index_Public_set_Void_UInt32_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_get_metrics_Public_get_GlyphMetrics_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_set_metrics_Public_set_Void_GlyphMetrics_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_get_glyphRect_Public_get_GlyphRect_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_set_glyphRect_Public_set_Void_GlyphRect_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_get_scale_Public_get_Single_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_get_atlasIndex_Public_get_Int32_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_set_atlasIndex_Public_set_Void_Int32_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_GlyphMarshallingStruct_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_GlyphMetrics_GlyphRect_Single_Int32_0;
	}
}
